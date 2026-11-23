#include "FFTSSouthside.h"
#include "Camera/CameraComponent.h"
#include "Components/CapsuleComponent.h"
#include "Components/StaticMeshComponent.h"
#include "Components/TextRenderComponent.h"
#include "Engine/Canvas.h"
#include "Engine/StaticMesh.h"
#include "Engine/StaticMeshActor.h"
#include "Engine/World.h"
#include "EngineUtils.h"
#include "FFTSFightDirector.h"
#include "FFTSGameMode.h"
#include "FFTSGameSubsystem.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "GameFramework/SpringArmComponent.h"
#include "Kismet/GameplayStatics.h"
#include "Materials/MaterialInstanceDynamic.h"

using ffts::ActAction;
using ffts::ActResult;

static FString S(const std::string& V) { return UFFTSGameSubsystem::FromStd(V); }
static std::string Std(const FString& V) { return UFFTSGameSubsystem::ToStd(V); }
static const TCHAR* AutosaveSlot = TEXT("autosave");
static constexpr float HalfHeight = 92.f;   // capsule half height of the fighter bodies

// ================================================================================================ game mode
AFFTSSouthsideGameMode::AFFTSSouthsideGameMode()
{
	PlayerControllerClass = AFFTSSouthsideController::StaticClass();
	HUDClass = AFFTSSouthsideHUD::StaticClass();
	DefaultPawnClass = AFFTSExplorerCharacter::StaticClass();
}

void AFFTSSouthsideGameMode::StartPlay()
{
	AFFTSGameMode::EnsureLights(GetWorld());
	if (!TActorIterator<AFFTSSouthsideDirector>(GetWorld()))
		GetWorld()->SpawnActor<AFFTSSouthsideDirector>(FVector::ZeroVector, FRotator::ZeroRotator);
	Super::StartPlay();
}

// ================================================================================================ player body
AFFTSExplorerCharacter::AFFTSExplorerCharacter()
{
	bUseControllerRotationYaw = false;
	UCharacterMovementComponent* Move = GetCharacterMovement();
	Move->bOrientRotationToMovement = true;
	Move->RotationRate = FRotator(0, 540.f, 0);
	Move->MaxWalkSpeed = 450.f;   // 4.5 m/s walk, 7 m/s sprint, as in the browser build

	CameraBoom = CreateDefaultSubobject<USpringArmComponent>(TEXT("CameraBoom"));
	CameraBoom->SetupAttachment(GetCapsuleComponent());
	CameraBoom->TargetArmLength = 520.f;
	CameraBoom->SocketOffset = FVector(0, 0, 80.f);
	CameraBoom->bUsePawnControlRotation = true;
	CameraBoom->bEnableCameraLag = true;
	CameraBoom->CameraLagSpeed = 10.f;

	FollowCamera = CreateDefaultSubobject<UCameraComponent>(TEXT("FollowCamera"));
	FollowCamera->SetupAttachment(CameraBoom, USpringArmComponent::SocketName);
	FollowCamera->bUsePawnControlRotation = false;
}

void AFFTSExplorerCharacter::BeginPlay()
{
	Super::BeginPlay();
	SetTint(FLinearColor(0.10f, 0.28f, 0.70f));   // same blue as in fights
}

void AFFTSExplorerCharacter::SetSprint(bool bOn) { GetCharacterMovement()->MaxWalkSpeed = bOn ? 700.f : 450.f; }

void AFFTSExplorerCharacter::Tick(float DeltaSeconds)
{
	Super::Tick(DeltaSeconds);
	// No walk cycle has been authored yet, so the body holds the street stance while moving (see the plan, A4).
	ClipTime += DeltaSeconds;
	ShowClip(TEXT("anim.street.stance_idle"), ClipTime, true);
}

// ================================================================================================ director
AFFTSSouthsideDirector::AFFTSSouthsideDirector()
{
	PrimaryActorTick.bCanEverTick = true;
}

UFFTSGameSubsystem* AFFTSSouthsideDirector::Game() const
{
	UGameInstance* GI = GetGameInstance();
	return GI ? GI->GetSubsystem<UFFTSGameSubsystem>() : nullptr;
}

APawn* AFFTSSouthsideDirector::PlayerPawn() const { return UGameplayStatics::GetPlayerPawn(this, 0); }

void AFFTSSouthsideDirector::BeginPlay()
{
	Super::BeginPlay();
	TintBase = LoadObject<UMaterialInterface>(nullptr, TEXT("/Game/FFTS/Materials/M_FFTSTint.M_FFTSTint"), nullptr, LOAD_NoWarn | LOAD_Quiet);
	UFFTSGameSubsystem* G = Game();
	if (!G || !G->IsContentValid())
	{
		AddToast(TEXT("Content failed to load - see the Output Log (LogFFTS)."), 30.f);
		return;
	}
	G->NewGame();   // the game instance outlives levels: drop anything the Dojo unlocked; the autosave loads on the first tick
	BuildWorld();
	SpawnNpcs();
}

AActor* AFFTSSouthsideDirector::SpawnBox(const FVector& Center, const FVector& SizeCm, float Yaw, const FLinearColor& Color, bool bCollide)
{
	UStaticMesh* Cube = LoadObject<UStaticMesh>(nullptr, TEXT("/Engine/BasicShapes/Cube.Cube"));
	if (!Cube) return nullptr;
	FActorSpawnParameters P; P.SpawnCollisionHandlingOverride = ESpawnActorCollisionHandlingMethod::AlwaysSpawn;
	AStaticMeshActor* A = GetWorld()->SpawnActor<AStaticMeshActor>(Center, FRotator(0, Yaw, 0), P);
	if (!A) return nullptr;
	A->SetMobility(EComponentMobility::Movable);
	UStaticMeshComponent* M = A->GetStaticMeshComponent();
	M->SetStaticMesh(Cube);
	A->SetActorScale3D(SizeCm / 100.f);   // the engine cube is 100 cm
	M->SetCollisionEnabled(bCollide ? ECollisionEnabled::QueryAndPhysics : ECollisionEnabled::NoCollision);
	if (TintBase)
	{
		UMaterialInstanceDynamic* MID = UMaterialInstanceDynamic::Create(TintBase, A);
		MID->SetVectorParameterValue(TEXT("Color"), Color);
		M->SetMaterial(0, MID);
	}
	return A;
}

static UTextRenderComponent* AddLabel(AActor* Owner, const FString& Text, const FVector& Where, const FColor& Color, float Size)
{
	if (!Owner) return nullptr;
	UTextRenderComponent* T = NewObject<UTextRenderComponent>(Owner);
	if (USceneComponent* Root = Owner->GetRootComponent()) T->SetupAttachment(Root);
	T->RegisterComponent();
	T->SetText(FText::FromString(Text));
	T->SetHorizontalAlignment(EHTA_Center);
	T->SetWorldSize(Size);
	T->SetTextRenderColor(Color);
	T->SetAbsolute(false, true, true);   // world rotation / scale: faced to the camera every frame, not scaled by the box
	T->SetWorldLocation(Where);
	T->SetCollisionEnabled(ECollisionEnabled::NoCollision);
	return T;
}

void AFFTSSouthsideDirector::BuildWorld()
{
	UFFTSGameSubsystem* G = Game();
	const ffts::Json& L = G->GetSession().data().layout;
	using G_t = UFFTSGameSubsystem;

	// Ground (sim SizeX along sim X = Unreal Y, SizeZ along sim Z = Unreal X), slightly below 0 so roads show.
	const double SizeX = L["SizeX"].num(400), SizeZ = L["SizeZ"].num(400);
	SpawnBox(FVector(0, 0, -50.f), FVector(SizeZ * 100.0, SizeX * 100.0, 100.0), 0.f, FLinearColor(0.16f, 0.17f, 0.15f), true);

	// Roads: flat strips from (X1,Z1) to (X2,Z2).
	for (const ffts::Json& R : L["Roads"].items())
	{
		const FVector A = G_t::ToUe(R["X1"].num(), R["Z1"].num()), B = G_t::ToUe(R["X2"].num(), R["Z2"].num());
		const FVector D = B - A;
		const double Len = D.Size2D() + R["Width"].num(8) * 100.0;   // overlap at the ends so corners close
		SpawnBox((A + B) * 0.5 + FVector(0, 0, 1.f), FVector(Len, R["Width"].num(8) * 100.0, 2.0), static_cast<float>(FMath::RadiansToDegrees(FMath::Atan2(D.Y, D.X))),
			FLinearColor(0.05f, 0.05f, 0.055f), false);
	}

	// Locations: one box per building, coloured from the layout, with its name above it.
	for (const ffts::Json& Loc : L["Locations"].items())
	{
		const double H = Loc["Height"].num(4);
		const ffts::UePoint Size = ffts::simSizeToUe(Loc["Width"].num(), Loc["Depth"].num(), H);
		const FVector C = G_t::ToUe(Loc["X"].num(), Loc["Z"].num(), H * 0.5);
		const FLinearColor Col = FLinearColor(FColor::FromHex(S(Loc["Color"].strOr("#888888"))));
		// Streets, lots and courts are open ground: a flat tinted pad instead of a solid box.
		const std::string& Type = Loc["Type"].str();
		const bool bOpen = Type == "street" || Type == "court" || Type == "hq";
		AActor* Box = SpawnBox(bOpen ? G_t::ToUe(Loc["X"].num(), Loc["Z"].num(), 0.02) : C, bOpen ? FVector(Size.X, Size.Y, 4.0) : FVector(Size.X, Size.Y, Size.Z), 0.f, Col, !bOpen);
		AddLabel(Box, S(Loc["DisplayName"].str()), G_t::ToUe(Loc["X"].num(), Loc["Z"].num(), H + 1.5), FColor(255, 236, 200), 120.f);
	}

	// Markers: interactions (yellow) and garage doors (blue).
	for (const ffts::Interactable& M : G->Explore().markers())
	{
		const bool bGarage = M.kind == ffts::InteractKind::Garage;
		AActor* A = SpawnBox(G_t::ToUe(M.x, M.z, bGarage ? 0.6 : 1.0), bGarage ? FVector(80, 80, 120) : FVector(45, 45, 45), 45.f,
			bGarage ? FLinearColor(0.30f, 0.79f, 0.94f) : FLinearColor(0.95f, 0.76f, 0.31f), false);
		if (bGarage) AddLabel(A, S(M.prompt).Replace(TEXT("Open "), TEXT("")), G_t::ToUe(M.x, M.z, 2.2), FColor(191, 239, 255), 70.f);
	}

	// Race starts: a sign over the start line.
	for (const ffts::Json& Race : G->GetSession().data().races.items())
		for (const ffts::Json& Loc : L["Locations"].items())
			if (Loc["Id"].str() == Race["LocationId"].str())
			{
				AActor* Sign = SpawnBox(G_t::ToUe(Loc["X"].num(), Loc["Z"].num(), 0.05), FVector(20, 20, 10), 0.f, FLinearColor(0.47f, 0.04f, 0.12f), false);
				AddLabel(Sign, TEXT("RACE - ") + S(Race["DisplayName"].str()) + TEXT(" - drive here"), G_t::ToUe(Loc["X"].num(), Loc["Z"].num(), 4.0), FColor(255, 214, 220), 90.f);
			}
}

void AFFTSSouthsideDirector::SpawnNpcs()
{
	UFFTSGameSubsystem* G = Game();
	FActorSpawnParameters P; P.SpawnCollisionHandlingOverride = ESpawnActorCollisionHandlingMethod::AlwaysSpawn;
	for (const auto& KV : G->GetSession().world->npcs)
	{
		const FString Id = S(KV.first);
		const FVector At = UFFTSGameSubsystem::ToUe(KV.second.pos.x, KV.second.pos.z) + FVector(0, 0, HalfHeight);
		AFFTSFighterCharacter* Body = GetWorld()->SpawnActor<AFFTSFighterCharacter>(AFFTSFighterCharacter::StaticClass(), At, FRotator::ZeroRotator, P);
		if (!Body) continue;
		Body->GetCharacterMovement()->SetMovementMode(MOVE_None);   // the living world owns NPC positions
		Body->SetActorEnableCollision(false);
		Body->SetTint(FLinearColor::MakeFromHSV8(static_cast<uint8>(GetTypeHash(Id) & 0xFF), 150, 190));
		FFFTSNpcView V;
		V.Body = Body;
		V.Label = AddLabel(Body, S(G->GetSession().npcName(KV.first)), At + FVector(0, 0, 130.f), FColor::White, 40.f);
		Npcs.Add(Id, V);
	}
}

void AFFTSSouthsideDirector::UpdateNpcs(float Dt, const FVector& PlayerLoc)
{
	UFFTSGameSubsystem* G = Game();
	ffts::LivingWorld& W = *G->GetSession().world;
	for (auto& KV : Npcs)
	{
		AFFTSFighterCharacter* Body = KV.Value.Body;
		const ffts::WorldNpc* N = W.npc(Std(KV.Key));
		if (!Body || !N) continue;
		const bool bVisible = !KV.Value.bHidden && !G->Explore().npcIndoors(N->id);
		Body->SetActorHiddenInGame(!bVisible);
		const FVector Target = UFFTSGameSubsystem::ToUe(N->pos.x, N->pos.z) + FVector(0, 0, HalfHeight);
		const FVector Cur = Body->GetActorLocation();
		const double Dist = FVector::Dist(Cur, Target);
		// Ease toward the simulated spot like the browser build; snap if it is far (schedules can teleport off-screen).
		const float Speed = static_cast<float>((W.speed(N->id) * 1.5 + 0.5) * 100.0);
		Body->SetActorLocation(Dist > 3000.0 ? Target : FMath::VInterpConstantTo(Cur, Target, Dt, Speed));
		if (N->status == "Traveling") Body->SetActorRotation(FRotator(0, ffts::simHeadingToUeYaw(N->heading), 0));
		else if (!bFighting && FVector::Dist2D(PlayerLoc, Target) < 400.0) Body->SetActorRotation(FRotator(0, (PlayerLoc - Target).Rotation().Yaw, 0));
		Body->ShowClip(TEXT("anim.street.stance_idle"), GetWorld()->GetTimeSeconds(), true);
	}
}

void AFFTSSouthsideDirector::Tick(float Dt)
{
	Super::Tick(Dt);
	for (int32 i = ToastLines.Num() - 1; i >= 0; --i) if ((ToastLines[i].Life -= Dt) <= 0.f) ToastLines.RemoveAt(i);
	UFFTSGameSubsystem* G = Game();
	APawn* Pawn = PlayerPawn();
	if (!G || !G->IsContentValid() || !Pawn) return;

	// First frame with a pawn: put the player at the autosave position, or at the layout's spawn point.
	if (!bPlacedPlayer)
	{
		bPlacedPlayer = true;
		FVector Loaded;
		const ffts::Json& L = G->GetSession().data().layout;
		if (G->LoadFromSlot(AutosaveSlot, Loaded)) { Pawn->SetActorLocation(Loaded + FVector(0, 0, 20.f)); AddToast(TEXT("Welcome back. ") + G->GetClockText()); }
		else { Pawn->SetActorLocation(UFFTSGameSubsystem::ToUe(L["SpawnX"].num(), L["SpawnZ"].num(), 1.2)); AddToast(TEXT("Southside. ") + G->GetClockText()); }
	}

	const FVector Loc = Pawn->GetActorLocation();
	for (const FString& T : G->TakeToasts()) AddToast(T);
	if (bFighting) { UpdateNpcs(Dt, Loc); return; }   // the clock stops during fights, like the browser build

	G->TickWorld(Dt, Loc, !InDialogue());
	const ffts::GroundPoint P = UFFTSGameSubsystem::ToSim(Loc);
	const FString Entered = S(G->Explore().updatePlace(P.x, P.z));
	if (!Entered.IsEmpty()) Place = Entered;
	else if (G->Explore().currentLocation().empty()) Place.Reset();
	bHasCandidate = !InDialogue() && G->Explore().candidate(P.x, P.z, "", Candidate);
	UpdateNpcs(Dt, Loc);

	// Labels face the camera.
	if (APlayerController* PC = UGameplayStatics::GetPlayerController(this, 0))
		if (PC->PlayerCameraManager)
		{
			const FVector Cam = PC->PlayerCameraManager->GetCameraLocation();
			for (TActorIterator<AActor> It(GetWorld()); It; ++It)
			{
				TInlineComponentArray<UTextRenderComponent*> Labels(*It);
				for (UTextRenderComponent* T : Labels) T->SetWorldRotation(FRotator(0, (Cam - T->GetComponentLocation()).Rotation().Yaw, 0));
			}
		}

	AutosaveIn -= Dt;
	if (AutosaveIn <= 0.f || bWantSave) SaveNow();
}

void AFFTSSouthsideDirector::SaveNow()
{
	AutosaveIn = 60.f;
	bWantSave = false;
	if (InDialogue() || bFighting) { bWantSave = true; return; }   // save once things are settled
	if (UFFTSGameSubsystem* G = Game()) if (APawn* Pawn = PlayerPawn()) G->SaveToSlot(AutosaveSlot, Pawn->GetActorLocation());
}

void AFFTSSouthsideDirector::QuickSave() { SaveNow(); AddToast(TEXT("Saved.")); }

void AFFTSSouthsideDirector::QuickLoad()
{
	UFFTSGameSubsystem* G = Game(); APawn* Pawn = PlayerPawn();
	if (!G || !Pawn || bFighting) return;
	FVector Loaded;
	if (G->LoadFromSlot(AutosaveSlot, Loaded)) { Pawn->SetActorLocation(Loaded + FVector(0, 0, 20.f)); Place.Reset(); AddToast(TEXT("Loaded. ") + G->GetClockText()); }
	else AddToast(TEXT("No save yet."));
}

void AFFTSSouthsideDirector::AddToast(const FString& Text, float Seconds)
{
	if (Text.IsEmpty()) return;
	ToastLines.Add({ Text, Seconds });
	while (ToastLines.Num() > 5) ToastLines.RemoveAt(0);
}

bool AFFTSSouthsideDirector::InDialogue() const
{
	UFFTSGameSubsystem* G = Game();
	return G && G->ActiveDialogue() != nullptr;
}

bool AFFTSSouthsideDirector::ObjectiveMarker(FVector& Out, FString& Text) const
{
	UFFTSGameSubsystem* G = Game();
	if (!G || !G->IsContentValid()) return false;
	const ffts::ObjectiveTarget T = G->Explore().objectiveTarget();
	Text = S(T.text);
	if (!T.hasPoint) return false;
	Out = UFFTSGameSubsystem::ToUe(T.x, T.z, 2.5);
	return true;
}

// ------------------------------------------------------------------------------------------------ acting
void AFFTSSouthsideDirector::Act()
{
	UFFTSGameSubsystem* G = Game();
	if (!G || bFighting || InDialogue() || !bHasCandidate) return;
	HandleAct(G->Explore().activate(Candidate));
}

void AFFTSSouthsideDirector::HandleAct(const ActResult& R)
{
	UFFTSGameSubsystem* G = Game();
	if (!R.text.empty()) AddToast(S(R.text));
	if (R.save) bWantSave = true;
	switch (R.action)
	{
	case ActAction::Dialogue:
		DialogueCursor = 0;
		if (!G->StartDialogue(S(R.dialogueId), S(R.npcId))) AddToast(S(G->GetSession().npcName(R.npcId)) + TEXT(" has nothing to say."));
		break;
	case ActAction::Fight:
		BeginFight(S(R.fighterId), S(R.venue));
		break;
	case ActAction::OpenGarage:
	case ActAction::EnterCar:
		// Garage, driving and racing rules are ported (ffts::Game garage/racing); their Unreal screens are not built yet.
		AddToast(TEXT("Garages and driving are not in the Unreal build yet - they work in the browser build."));
		break;
	default:
		break;
	}
}

void AFFTSSouthsideDirector::MoveCursor(int32 Delta)
{
	UFFTSGameSubsystem* G = Game();
	if (!G || !G->ActiveDialogue()) return;
	const int32 N = static_cast<int32>(G->ActiveDialogue()->options().size());
	if (N > 0) DialogueCursor = (DialogueCursor + Delta + N) % N;
}

void AFFTSSouthsideDirector::ChooseOption(int32 Index)
{
	UFFTSGameSubsystem* G = Game();
	if (!G || !G->ActiveDialogue()) return;
	const std::vector<const ffts::Json*> Options = G->ActiveDialogue()->options();
	if (Index < 0 || Index >= static_cast<int32>(Options.size())) return;
	bool bEnded = false;
	const FString Fight = G->ChooseDialogue(S((*Options[Index])["Id"].str()), bEnded);
	DialogueCursor = 0;
	if (bEnded) bWantSave = true;
	if (!Fight.IsEmpty()) BeginFight(Fight, FString());
}

void AFFTSSouthsideDirector::BeginFight(const FString& FighterId, const FString& VenueIn)
{
	UFFTSGameSubsystem* G = Game();
	APawn* Pawn = PlayerPawn();
	if (!G || !Pawn || bFighting) return;
	G->EndDialogue();
	ffts::Game& Session = G->GetSession();
	ffts::Explorer& Ex = G->Explore();
	const ffts::GroundPoint P = UFFTSGameSubsystem::ToSim(Pawn->GetActorLocation());
	const std::string NpcId = ffts::Explorer::npcForFighter(Std(FighterId));
	const std::string Venue = VenueIn.IsEmpty() ? Ex.venueAt(P.x, P.z) : Std(VenueIn);
	const std::string LocationId = Ex.currentLocation();
	const std::vector<std::string> Witnesses = Ex.witnesses(P.x, P.z, NpcId);
	AddToast(S(Ex.fightToast(NpcId, Venue)));

	bFighting = true;
	Pawn->SetActorHiddenInGame(true);
	if (FFFTSNpcView* V = Npcs.Find(S(NpcId))) V->bHidden = true;

	const FVector Origin = Pawn->GetActorLocation();
	const FTransform T(FRotator::ZeroRotator, Origin);
	AFFTSFightDirector* D = GetWorld()->SpawnActorDeferred<AFFTSFightDirector>(AFFTSFightDirector::StaticClass(), T, this, nullptr,
		ESpawnActorCollisionHandlingMethod::AlwaysSpawn);
	if (!D) { bFighting = false; Pawn->SetActorHiddenInGame(false); return; }
	D->FightOrigin = Origin;
	D->bStoryMode = true;
	D->StoryOpponentId = FighterId;
	D->StorySeed = static_cast<uint64>(Session.minutes * 31 + Session.fightCount);   // same seed rule as the browser build
	TWeakObjectPtr<AFFTSSouthsideDirector> WeakThis(this);
	const std::string Fighter = Std(FighterId);
	D->OnStoryFightOver = [WeakThis, Fighter, NpcId, Venue, LocationId, Witnesses](const ffts::FightResult& Result)
	{
		AFFTSSouthsideDirector* Self = WeakThis.Get();
		if (!Self) return;
		UFFTSGameSubsystem* G2 = Self->Game();
		if (!G2) return;
		const bool bWon = G2->GetSession().onFight(Result.winnerId, Result.method, Fighter, Venue, LocationId, Witnesses);
		const FString Name = S(G2->GetSession().npcName(NpcId));
		Self->AddToast(bWon ? FString::Printf(TEXT("You beat %s."), *Name) : FString::Printf(TEXT("%s got the better of you."), *Name));
		if (FFFTSNpcView* V = Self->Npcs.Find(S(NpcId))) V->bHidden = false;
		if (APawn* Pw = Self->PlayerPawn()) Pw->SetActorHiddenInGame(false);
		Self->bFighting = false;
		Self->bWantSave = true;
	};
	UGameplayStatics::FinishSpawningActor(D, T);
}

// ================================================================================================ input
AFFTSSouthsideDirector* AFFTSSouthsideController::SouthsideDirector()
{
	if (!CachedWorld.IsValid())
		for (TActorIterator<AFFTSSouthsideDirector> It(GetWorld()); It; ++It) { CachedWorld = *It; break; }
	return CachedWorld.Get();
}

void AFFTSSouthsideController::TickWithoutFight(float Dt)
{
	AFFTSSouthsideDirector* W = SouthsideDirector();
	if (!W) return;
	if (WasInputKeyJustPressed(EKeys::F5)) { W->QuickSave(); return; }
	if (WasInputKeyJustPressed(EKeys::F9)) { W->QuickLoad(); return; }
	if (WasInputKeyJustPressed(EKeys::F3)) { UGameplayStatics::OpenLevel(this, FName(*UGameplayStatics::GetCurrentLevelName(this))); return; }   // back to the Dojo

	if (W->InDialogue())
	{
		// 1-4 pick directly; W/S, arrows, D-pad or the stick move the cursor; E, Enter or A confirms.
		static const FKey Numbers[] = { EKeys::One, EKeys::Two, EKeys::Three, EKeys::Four, EKeys::Five };
		for (int32 i = 0; i < 5; ++i) if (WasInputKeyJustPressed(Numbers[i])) { W->ChooseOption(i); return; }
		const float StickY = GetInputAnalogKeyState(EKeys::Gamepad_LeftY);
		StickRepeat -= Dt;
		int32 Delta = 0;
		if (WasInputKeyJustPressed(EKeys::W) || WasInputKeyJustPressed(EKeys::Up) || WasInputKeyJustPressed(EKeys::Gamepad_DPad_Up)) Delta = -1;
		if (WasInputKeyJustPressed(EKeys::S) || WasInputKeyJustPressed(EKeys::Down) || WasInputKeyJustPressed(EKeys::Gamepad_DPad_Down)) Delta = 1;
		if (Delta == 0 && FMath::Abs(StickY) > 0.6f && StickRepeat <= 0.f) { Delta = StickY > 0 ? -1 : 1; StickRepeat = 0.25f; }
		if (FMath::Abs(StickY) < 0.3f) StickRepeat = 0.f;
		if (Delta) W->MoveCursor(Delta);
		if (WasInputKeyJustPressed(EKeys::E) || WasInputKeyJustPressed(EKeys::Enter) || WasInputKeyJustPressed(EKeys::Gamepad_FaceButton_Bottom))
			W->ChooseOption(W->Cursor());
		return;
	}

	APawn* P = GetPawn();
	if (!P) return;
	// Camera: mouse or right stick.
	float MX = 0, MY = 0;
	GetInputMouseDelta(MX, MY);
	AddYawInput(MX * 1.0f + GetInputAnalogKeyState(EKeys::Gamepad_RightX) * 140.f * Dt);
	AddPitchInput(-MY * 1.0f - GetInputAnalogKeyState(EKeys::Gamepad_RightY) * 100.f * Dt);

	// Movement relative to the camera: WASD / arrows or the left stick.
	FVector2D Axis(GetInputAnalogKeyState(EKeys::Gamepad_LeftX), GetInputAnalogKeyState(EKeys::Gamepad_LeftY));
	if (Axis.Size() < 0.2f) Axis = FVector2D::ZeroVector;
	const bool bStickFull = Axis.Size() > 0.97f;   // a fully pushed stick runs, like the browser build
	if (IsInputKeyDown(EKeys::W) || IsInputKeyDown(EKeys::Up)) Axis.Y += 1.f;
	if (IsInputKeyDown(EKeys::S) || IsInputKeyDown(EKeys::Down)) Axis.Y -= 1.f;
	if (IsInputKeyDown(EKeys::D) || IsInputKeyDown(EKeys::Right)) Axis.X += 1.f;
	if (IsInputKeyDown(EKeys::A) || IsInputKeyDown(EKeys::Left)) Axis.X -= 1.f;
	if (Axis.Size() > 1.f) Axis.Normalize();
	const FRotator Yaw(0, GetControlRotation().Yaw, 0);
	P->AddMovementInput(FRotationMatrix(Yaw).GetUnitAxis(EAxis::X), Axis.Y);
	P->AddMovementInput(FRotationMatrix(Yaw).GetUnitAxis(EAxis::Y), Axis.X);
	if (AFFTSExplorerCharacter* C = Cast<AFFTSExplorerCharacter>(P))
		C->SetSprint(IsInputKeyDown(EKeys::LeftShift) || bStickFull);

	if (WasInputKeyJustPressed(EKeys::E) || WasInputKeyJustPressed(EKeys::Gamepad_FaceButton_Bottom)) W->Act();
}

// ================================================================================================ HUD
void AFFTSSouthsideHUD::DrawHUD()
{
	AFFTSSouthsideDirector* W = nullptr;
	for (TActorIterator<AFFTSSouthsideDirector> It(GetWorld()); It; ++It) { W = *It; break; }
	if (W && W->InFight()) { Super::DrawHUD(); return; }   // the fight HUD
	AHUD::DrawHUD();
	if (!Canvas || !W) return;
	UFFTSGameSubsystem* G = W->Game();
	const float SW = Canvas->SizeX, SH = Canvas->SizeY;
	const AFFTSPlayerController* PC = Cast<AFFTSPlayerController>(GetOwningPlayerController());
	const bool bPad = PC && PC->UsingGamepad();

	if (G && G->IsContentValid())
	{
		Text(G->GetClockText(), 40, 30, FLinearColor::White, 1.3f);
		Text(G->GetMoneyText(), 40, 60, FLinearColor(0.55f, 0.95f, 0.55f), 1.2f);
		if (!W->PlaceName().IsEmpty()) Text(W->PlaceName(), 40, 90, FLinearColor(1.f, 0.85f, 0.5f));
		FString Title, Objective;
		G->GetTrackedMission(Title, Objective);
		if (!Title.IsEmpty())
		{
			Text(Title, SW - 460, 30, FLinearColor(1.f, 0.85f, 0.4f), 1.2f);
			Text(Objective, SW - 460, 58, FLinearColor::White);
		}
		FVector Mark; FString MarkText;
		if (W->ObjectiveMarker(Mark, MarkText))
		{
			const FVector Screen = Project(Mark);
			if (Screen.Z > 0)   // in front of the camera
			{
				const float X = FMath::Clamp<float>(Screen.X, 30.f, SW - 30.f), Y = FMath::Clamp<float>(Screen.Y, 30.f, SH - 30.f);
				const APawn* Pawn = GetOwningPawn();
				const int32 Metres = Pawn ? FMath::RoundToInt(FVector::Dist2D(Pawn->GetActorLocation(), Mark) / 100.f) : 0;
				Text(FString::Printf(TEXT("v %d m"), Metres), X - 24, Y - 12, FLinearColor(1.f, 0.8f, 0.2f), 1.2f);
			}
		}
	}

	float Y = SH * 0.30f;
	for (const FFFTSToast& T : W->Toasts()) { Text(T.Text, 40, Y, FLinearColor(0.95f, 0.95f, 0.95f, FMath::Clamp(T.Life, 0.f, 1.f))); Y += 26; }

	if (G && G->ActiveDialogue())
	{
		ffts::DialogueRunner* D = G->ActiveDialogue();
		const float BoxY = SH * 0.62f;
		DrawRect(FLinearColor(0, 0, 0, 0.72f), 30, BoxY, SW - 60, SH - BoxY - 30);
		Text(UFFTSGameSubsystem::FromStd(D->speaker()), 60, BoxY + 18, FLinearColor(1.f, 0.85f, 0.4f), 1.2f);
		Text(UFFTSGameSubsystem::FromStd(D->line()), 60, BoxY + 50, FLinearColor::White, 1.1f);
		float OY = BoxY + 100;
		int32 i = 0;
		for (const ffts::Json* O : D->options())
		{
			const bool bSel = i == W->Cursor();
			const FString Tone = UFFTSGameSubsystem::FromStd((*O)["Tone"].str());
			FString Line = FString::Printf(TEXT("%s%d. %s"), bSel ? TEXT("> ") : TEXT("  "), i + 1, *UFFTSGameSubsystem::FromStd((*O)["Text"].str()));
			if (!Tone.IsEmpty() && Tone != TEXT("Neutral")) Line += FString::Printf(TEXT("   [%s]"), *Tone);
			Text(Line, 70, OY, bSel ? FLinearColor(1.f, 0.9f, 0.4f) : FLinearColor(0.85f, 0.85f, 0.85f));
			OY += 28; ++i;
		}
		Text(bPad ? TEXT("D-pad/stick choose   A confirm") : TEXT("1-5 or W/S + E to choose"), 60, SH - 56, FLinearColor(0.7f, 0.7f, 0.7f), 0.85f);
		return;
	}

	const FString Prompt = W->Prompt();
	if (!Prompt.IsEmpty()) Text(FString::Printf(TEXT("%s  %s"), bPad ? TEXT("(A)") : TEXT("[E]"), *Prompt), SW * 0.5f - 120, SH * 0.72f, FLinearColor::White, 1.3f);
	Text(bPad ? TEXT("Left stick move (push fully to run)  Right stick camera  A act")
		: TEXT("WASD move  Shift run  Mouse camera  E act  F5 save  F9 load  F3 Dojo"), 40, SH - 30, FLinearColor(0.7f, 0.7f, 0.7f), 0.85f);
}

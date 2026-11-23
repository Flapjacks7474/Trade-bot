#pragma once

// Southside: the open-world story mode. Everything rule-related lives in FFTSCore (ffts::Game + ffts::Explorer);
// these classes only build a graybox of southside_layout.json, move actors, read input and draw the HUD.
// Reference: WebPrototype/src/game/main.js. Positions convert through UFFTSGameSubsystem::ToUe / ToSim (FFTSCoords.h).
//
// Play it: open any map (the empty Dojo map is fine) with the game mode alias "southside":
//   console: open Dojo?game=southside     |   in the Dojo: F2, or hold View and press Menu on the controller.

#include "CoreMinimal.h"
#include "FFTSExplore.h"
#include "FFTSFighterCharacter.h"
#include "FFTSHUD.h"
#include "FFTSPlayerController.h"
#include "GameFramework/GameModeBase.h"
#include "FFTSSouthside.generated.h"

class UCameraComponent;
class USpringArmComponent;
class UTextRenderComponent;
class UFFTSGameSubsystem;
class UMaterialInterface;

UCLASS()
class FIGHTFORTHESOUTH_API AFFTSSouthsideGameMode : public AGameModeBase
{
	GENERATED_BODY()

public:
	AFFTSSouthsideGameMode();
	virtual void StartPlay() override;
};

/** The player on foot: the fight body plus a third-person camera on a spring arm (mouse / right stick). */
UCLASS()
class FIGHTFORTHESOUTH_API AFFTSExplorerCharacter : public AFFTSFighterCharacter
{
	GENERATED_BODY()

public:
	AFFTSExplorerCharacter();
	void SetSprint(bool bOn);

	UPROPERTY(VisibleAnywhere, Category = "FFTS") TObjectPtr<USpringArmComponent> CameraBoom;
	UPROPERTY(VisibleAnywhere, Category = "FFTS") TObjectPtr<UCameraComponent> FollowCamera;

protected:
	virtual void BeginPlay() override;
	virtual void Tick(float DeltaSeconds) override;

private:
	float ClipTime = 0.f;
};

/** One NPC's body in the street, following ffts::LivingWorld. */
USTRUCT()
struct FFFTSNpcView
{
	GENERATED_BODY()
	UPROPERTY() TObjectPtr<AFFTSFighterCharacter> Body;
	UPROPERTY() TObjectPtr<UTextRenderComponent> Label;
	bool bHidden = false;   // in a fight
};

/** A toast line on screen. */
struct FFFTSToast { FString Text; float Life = 0.f; };

/**
 * Runs Southside: builds the graybox, ticks the session (clock, NPCs), fires location triggers, finds what the player
 * can interact with, carries out "act", runs dialogue choices, starts story fights through AFFTSFightDirector and
 * applies their consequences, and autosaves (every minute, after resting, after fights) to the "autosave" slot.
 */
UCLASS()
class FIGHTFORTHESOUTH_API AFFTSSouthsideDirector : public AActor
{
	GENERATED_BODY()

public:
	AFFTSSouthsideDirector();

	// ---- called by the controller
	void Act();
	void ChooseOption(int32 Index);
	void MoveCursor(int32 Delta);
	void QuickSave();
	void QuickLoad();

	// ---- read by the HUD
	bool InDialogue() const;
	bool InFight() const { return bFighting; }
	const TArray<FFFTSToast>& Toasts() const { return ToastLines; }
	FString Prompt() const { return bHasCandidate ? FString(UTF8_TO_TCHAR(Candidate.prompt.c_str())) : FString(); }
	FString PlaceName() const { return Place; }
	int32 Cursor() const { return DialogueCursor; }
	UFFTSGameSubsystem* Game() const;
	/** Objective marker in Unreal space; false when the tracked objective has no place. */
	bool ObjectiveMarker(FVector& OutLocation, FString& OutText) const;

	void AddToast(const FString& Text, float Seconds = 4.f);

protected:
	virtual void BeginPlay() override;
	virtual void Tick(float DeltaSeconds) override;

private:
	void BuildWorld();
	void SpawnNpcs();
	void UpdateNpcs(float DeltaSeconds, const FVector& PlayerLoc);
	void HandleAct(const ffts::ActResult& R);
	void BeginFight(const FString& FighterId, const FString& Venue);
	void SaveNow();
	APawn* PlayerPawn() const;
	AActor* SpawnBox(const FVector& Center, const FVector& SizeCm, float Yaw, const FLinearColor& Color, bool bCollide);

	UPROPERTY() TMap<FString, FFFTSNpcView> Npcs;
	UPROPERTY() TObjectPtr<UMaterialInterface> TintBase;
	ffts::Interactable Candidate;
	bool bHasCandidate = false;
	bool bPlacedPlayer = false;
	bool bFighting = false;
	bool bWantSave = false;
	float AutosaveIn = 60.f;
	FString Place;
	int32 DialogueCursor = 0;
	TArray<FFFTSToast> ToastLines;
};

/** Explore / dialogue input. Fights go through AFFTSPlayerController's fight input unchanged. */
UCLASS()
class FIGHTFORTHESOUTH_API AFFTSSouthsideController : public AFFTSPlayerController
{
	GENERATED_BODY()

protected:
	virtual void TickWithoutFight(float DeltaTime) override;

private:
	AFFTSSouthsideDirector* SouthsideDirector();
	TWeakObjectPtr<AFFTSSouthsideDirector> CachedWorld;
	float StickRepeat = 0.f;
};

/** Clock, money, place, mission, objective marker, toasts, prompt and the dialogue box; the fight HUD during fights. */
UCLASS()
class FIGHTFORTHESOUTH_API AFFTSSouthsideHUD : public AFFTSHUD
{
	GENERATED_BODY()

public:
	virtual void DrawHUD() override;
};

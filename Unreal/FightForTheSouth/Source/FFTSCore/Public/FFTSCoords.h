// FIGHT FOR THE SOUTH - FFTSCore
// The one place that converts between simulation space and Unreal space. Engine-free so it can be tested.
//
// Simulation (the JSON data, the browser build, FFTSCore): metres on the ground plane X/Z, Y up, heading in degrees
//   with 0 = +Z turning clockwise (seen from above) toward +X.
// Unreal: centimetres, Z up, yaw in degrees with 0 = +X turning toward +Y.
//
//   UE.X = sim.z * 100      UE.Y = sim.x * 100      UE.Z = sim.y * 100      UE yaw = sim heading
//
// Swapping the two ground axes also swaps handedness, which cancels the right-handed (three.js) / left-handed (Unreal)
// difference, so maps are not mirrored and "clockwise from above" means the same thing in both.
#pragma once

namespace ffts {

constexpr double CmPerMetre = 100.0;

struct GroundPoint { double x = 0, z = 0; };       // simulation metres
struct UePoint { double X = 0, Y = 0, Z = 0; };     // Unreal centimetres

inline UePoint simToUe(double simX, double simZ, double simY = 0) {
    UePoint p;
    p.X = simZ * CmPerMetre;
    p.Y = simX * CmPerMetre;
    p.Z = simY * CmPerMetre;
    return p;
}

inline GroundPoint ueToSim(double ueX, double ueY) {
    GroundPoint g;
    g.x = ueY / CmPerMetre;
    g.z = ueX / CmPerMetre;
    return g;
}

inline double simHeadingToUeYaw(double headingDeg) { return headingDeg; }
inline double ueYawToSimHeading(double yawDeg) { return yawDeg; }

/** A layout box (Width along sim X, Depth along sim Z) as an Unreal extent: X gets Depth, Y gets Width. */
inline UePoint simSizeToUe(double width, double depth, double height) {
    UePoint p;
    p.X = depth * CmPerMetre;
    p.Y = width * CmPerMetre;
    p.Z = height * CmPerMetre;
    return p;
}

} // namespace ffts

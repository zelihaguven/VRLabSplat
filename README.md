# VR Lab Splat

VR training app for the university chemistry lab. You stand at 4 spots in the lab and see each spot as a **3D Gaussian splat**, so the room has real depth in the headset (both eyes see it in 3D, and things move correctly when you lean). Two device trainings: centrifuge (Nüve NF 1200R) and drying oven (VWR DRY-Line).

**Team:** Taha Zeeshan, Isra Sytari, Zeliha Ilgın Güven (Group 7)

## How we got here
1. **[VRLabDigitalTwin](https://github.com/zelihaguven/VRLabDigitalTwin)**: 3D Gaussian Splatting of the real lab from our photos (COLMAP + gsplat on Kaggle). The splat looks good at the photo spots but gets blurry as soon as you move away, and small parts like the centrifuge tube were not visible. We could not go back to the lab to take more photos.
2. **[VRLabPanorama](https://github.com/zelihaguven/VRLabPanorama)**: one 360° panorama per spot, made with ChatGPT from our real lab photos (4 photos per spot). Clear images, but flat: no depth in the headset. Its project document: [Docs/PRD.pdf](Docs/PRD.pdf).
3. **VRLabSplat (this repo)**: the same panoramas turned back into 3D Gaussian splats, plus all the training features of VRLabPanorama.

The only AI image step is making the panoramas from our real photos (lighting and 360° stitching). Everything else is our own pipeline and code.

## Panorama → 3D Gaussian splat
Notebook: [`Tools/pano_to_splat_kaggle.ipynb`](Tools/pano_to_splat_kaggle.ipynb) (Kaggle, GPU T4, a few minutes for all 4 spots).
1. The panorama is cut into 6 perspective views (100° each, so they overlap).
2. **Depth Anything V2 (metric, indoor)** estimates the depth of each view in metres.
3. The 6 depth maps are aligned on their overlaps and merged into one depth panorama. The scale is set so the floor below the camera is 1.5 m away.
4. Every pixel becomes one Gaussian at its depth (1280×640 panorama, about 520,000 Gaussians per spot), saved as a standard 3DGS `.ply`.
5. Unity shows it with [aras-p/UnityGaussianSplatting](https://github.com/aras-p/UnityGaussianSplatting). Each spot turns on its own splat.

Limit: one photo per spot, so the hidden side of objects is empty. Small head movements (about half a metre) look right; walking further shows gaps.

## Features (same as VRLabPanorama)
- Start menu: "Laboratuvarı Gez" (free tour), "Santrifüj Eğitimi", "Etüv Eğitimi". "Ana Menü" button on the left wrist.
- Free tour: info cards on the objects at each spot. Blue buttons jump between the 4 spots.
- Trainings: safety checklist, 7 steps, progress bar, error counter (3 errors = failed), result screen.
- Sounds and controller vibration for right/wrong steps. A dropped part counts as an error.

## Setup
1. Clone the repo and open it with **Unity 6000.3.28f1**.
2. The 4 splat files (`pano_giris.ply`, `pano_pencere.ply`, `pano_kimyasal.ply`, `pano_santrifuj.ply`, 123 MB each) are not in git. Get them from our Drive or make them with the notebook, and put them in `Assets/StreamingAssets/`.
3. Open `Assets/Scenes/PanoramaTour.unity`.

## Try it without a headset
Game view, press Play, click into the Game view.
- Look: hold right mouse + drag. Left controller: `B`, right controller: `N`.
- See the depth: press `H` (head mode) and move with `W/A/S/D`.
- Buttons: trigger `T`. The tube is grabbed with grip `G`.

## Quest build
File → Build Profiles → Android → Switch Platform → Build. Install the APK with SideQuest or `adb install` (developer mode on). The splat files are packed into the APK. Not tested on the headset yet.

## Tech
Unity 6000.3.28f1, URP, OpenXR (Meta Quest), XR Interaction Toolkit 3.3.2, Gaussian Splatting package by Aras Pranckevičius, Depth Anything V2.

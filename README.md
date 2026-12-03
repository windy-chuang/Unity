# Field Synthetic Data Generator (Unity Perception)

A Unity project that renders a soccer field scene and uses the [Unity Perception](https://github.com/Unity-Technologies/com.unity.perception) package to generate **labeled synthetic images**. Each image comes with annotations for field features: the **ball** and the **L-shaped and T-shaped line intersections** (`L_cross`, `T_cross`). You can use the data to train and test object detection and segmentation models.

The field textures (`spl_field_quarter_base_color`, `whole_field`, `field_lines_trans`) are a model of a RoboCup Standard Platform League–style pitch.

## Requirements

| | Version |
|---|---|
| Unity Editor | **6000.2.13f1** (Unity 6.2) |
| Render pipeline | High Definition Render Pipeline (HDRP) 17.2.0, which is active. The URP package is also installed. |
| Unity Perception | `com.unity.perception` 1.0.0-preview.1 |
| Input System | 1.14.2 |

Unity Package Manager installs every package listed in `Packages/manifest.json` when you first open the project.

## Getting started

1. Clone the repository:
   ```bash
   git clone https://github.com/windy-chuang/Unity.git
   ```
2. Open **Unity Hub**, choose **Add → Add project from disk**, and select the cloned folder.
   Use Editor version `6000.2.13f1` (Unity Hub will offer to install it if you don't have it).
3. Wait for the first import to finish. It can take a while because the project includes 4K textures.
4. Open the scene **`Assets/TutorialScene.unity`**. This is the data-generation scene.

## Generating a dataset

![TutorialScene open in the Unity Editor, with the SimulationScenario selected](docs/tutorial-scene.png)

*`TutorialScene` in the Unity Editor. The red circles mark the **SimulationScenario** object in the Hierarchy, its **Iteration Count** setting in the Inspector, and the **Play** button that starts generation.*

1. In `TutorialScene`, select the **SimulationScenario** GameObject.
   It is set up to run **100 iterations × 10 frames per iteration** (1,000 frames).
2. Press **Play**. Each iteration does two things:
   - the **Position Randomizer** places every object tagged with `PositionRandomizerTag` at a random spot on the field;
   - the camera and ball motion scripts (see below) move the view between frames.
3. When the run finishes, Perception writes the dataset in the **SOLO** format. To find or change the output folder, go to **Edit → Project Settings → Perception**.

### Labelers on the camera

The Perception Camera has these labelers enabled:

- **2D bounding boxes**
- **3D bounding boxes**
- **Semantic segmentation**
- **Object count**
- **Rendered object info**

### Label configs

| Asset | Labels |
|---|---|
| `Assets/TutorialIdLabelConfig.asset` | `ball`, `T_cross`, `T_cross (1)`, `L_cross (2)`, `L_cross (4)`, `Lcross (w_o light and world)`, `drink_whippingcream_lucerne` |
| `Assets/TutorialSemanticSegmentationLabelConfig.asset` | `T_cross (1)`, `L_cross (3)` |

To label a new object, add a **Labeling** component to it. Use a label that exists in the config, or add the label to the config.

## Scripts

All scripts are in `Assets/`.

| File | Class | What it does |
|---|---|---|
| `PositionRandomiser.cs` | `PositionRandomizer` | Perception randomizer. At the start of each iteration it moves every tagged object to a random local position: x ∈ [-2, 6], y = 0.05, z ∈ [-2, 5]. |
| `PositionRandomiserTag.cs` | `PositionRandomizerTag` | Tag component. Add it to an object to make the randomizer move that object. |
| `CameraTranslation.cs` | `CameraTranslation` | Moves the camera along a fixed direction at `moveSpeed` (default 1 unit/s). |
| `CameraMove.cs` | `CameraRotation` | Rotates the camera around the Y axis at `rotateSpeed` (default 200°/s). |
| `BallTranslation.cs` | `BallTranslation` | Moves the ball along the X axis at `moveSpeed` (default 0.1 unit/s). |

> Note: `CameraMove.cs` contains a class named `CameraRotation`. Unity works best when the file name and the class name are the same, so you may want to rename one of them.

## Project structure

```
Assets/
├── TutorialScene.unity          # Main data-generation scene (Perception setup)
├── OutdoorsScene.unity          # HDRP template sample scene (in Build Settings)
├── *.cs                         # Randomizer and motion scripts (see above)
├── T_cross.fbx / T_cross.prefab # T-intersection marker model
├── field_retry.fbx              # Field model
├── Material/                    # Field, line, grass, floor and wall materials; line shader graph
├── Grass004_4K_*.jpg            # PBR grass texture set
├── Samples/Perception/...       # Perception tutorial sample assets, plus custom prefabs (ball, Lcross, field)
└── Settings/                    # HDRP quality presets and sky/fog profile
Packages/                        # Package manifest and lock file
ProjectSettings/                 # Unity project settings
```

## Acknowledgements

- [Unity Perception package](https://github.com/Unity-Technologies/com.unity.perception) and its tutorial sample assets
- The `Grass004` PBR texture set

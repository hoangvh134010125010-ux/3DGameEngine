# L02 Starter

Starter cho Lesson 02 môn 3D Game Engine (Unity's virtual environment and User input).

## Cách dùng
1. Unity Hub > New project > Unity 6 (6000.3), template **Universal 3D**.
2. Kéo file `L02_starter.unitypackage` vào cửa sổ Project (hoặc Assets > Import Package > Custom Package…), bấm Import.
3. Mở scene trong `Assets/Scenes` theo từng Example.

Project dùng **Input System** (mặc định của template). Action Move có sẵn trong `Assets/InputSystem_Actions.inputactions` (Action Map Player).

## Có sẵn
- Scene `L02_Radar`: Floor dạng lưới, Ship ở gốc tọa độ, 6 Meteor trong nhóm Meteors.
- Scene `L02_SolarSystem`: nền tối, Sun (có Point Light), Earth ở (8, 0, 0), Moon là con của Earth ở local (2, 0, 0), Ship.
- Scene `L02_Viewer`: Floor, 6 Meteor làm mốc, Ship; Main Camera là con của Ship ở local (0, 4, -8).
- Prefab `Assets/Prefabs/L02`: Ship, Meteor (model trong `Assets/ThirdParty/KenneySpaceKit`).

## Phần học viên tự viết trong buổi học
Chưa có script gameplay nào. Mỗi script đặt đúng thư mục như đường dẫn ghi ở dòng đầu code trên slide, trong `namespace L02`:

| Example | Scene | Thư mục | Script |
|---|---|---|---|
| Radar | L02_Radar | `Assets/Scripts/L02/Vector` | Radar (gắn vào Ship, kéo 6 Meteor vào Targets) |
| Solar System | L02_SolarSystem | `Assets/Scripts/L02/Transform` | Orbit (gắn vào Sun, Earth, Ship) |
| Object Viewer | L02_Viewer | `Assets/Scripts/L02/Input` | ObjectViewer (gắn vào Ship, Camera = Main Camera, Move = Player/Move) |

Script của bài nằm trong `Assets/Scripts/L02/`, chia thư mục con theo chủ đề; script dùng chung giữa các bài để trong `Assets/Scripts/Shared/`. Chỉ tạo thư mục khi có script đặt vào, không tạo sẵn thư mục trống.

## Nguồn model
Kenney Space Kit (https://kenney.nl/assets/space-kit), giấy phép CC0.

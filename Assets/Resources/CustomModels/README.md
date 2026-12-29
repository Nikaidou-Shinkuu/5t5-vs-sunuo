# 外部精模即插即用热替换目录 (Custom Humanoid FBX / Prefab Hot-Swap)

本目录用于无代码热替换《咒术回战：新宿决战》中的任意 3D 角色模型。

## 使用方法
1. 将外部精模（支持 VRoid / MMD 转 FBX / Sketchfab / Blender 绑定模型）保存为 `.fbx` 或 `.prefab` 放入本目录 `Assets/Resources/CustomModels/`，并将文件名改为下表对应的角色 ID（例如 `gojo.fbx`、`sukuna_heian.fbx`）。
2. 在 Unity Inspector 中将导入的 FBX 的 `Rig -> Animation Type` 设为 **Humanoid**（或保持标准骨骼命名 `Hips / Head / LeftUpperArm / LeftLowerArm / RightUpperArm / RightLowerArm / LeftUpperLeg / LeftLowerLeg / RightUpperLeg / RightLowerLeg`）。
3. 重新运行或打包游戏即可生效：`CustomHumanoidLoader` 会自动完成以下工作：
   - 自动按目标角色身高归一化并贴合地面；
   - 自动将不透明材质升级为 `WarGod/AnimeToon` 动漫主机风三渲二 + 墨线描边（保留原贴图与主色调）；
   - 自动将 Humanoid 骨骼绑定到 `ShinjukuCharRig`，无缝接管全部战斗动作、结印、闪避与镜头追踪。

## 支持的角色 ID 列表
| 角色 ID | 对应角色 |
| --- | --- |
| `sukuna_meguna` | 两面宿傩（伏黑惠受肉 · 十影形态） |
| `sukuna_heian` | 两面宿傩（平安时代原身 · 四手） |
| `gojo` | 五条悟（新宿决战） |
| `mahoraga` | 八握剑异戒神将 · 魔虚罗 |
| `agito` | 嵌合兽 · 颚吐 |
| `kashimo` | 鹿紫云一 |
| `yuji` | 虎杖悠仁 |
| `higuruma` | 日车宽见 |
| `yuta` | 乙骨忧太 |
| `maki` | 禅院真希 |
| `kusakabe` | 日下部笃也 |
| `miguel` | 米格尔 |
| `larue` | 拉鲁 |
| `choso` | 胀相 |
| `todo` | 东堂葵 |
| `yujo` | 乙骨五条（Ch.261） |
| `angel` | 来栖华 · 天使 |
| `nobara` | 钉崎野蔷薇 |
| `fat_spidey` | 漫威联动 · 胖蜘蛛侠 |
| `clown_spidey` | 漫威联动 · 小丑蜘蛛侠 |
| `mj_spidey` | 漫威联动 · MJ 召唤蜘蛛侠 |
| `dog_guard` | 漫威联动 · 汪汪警卫 |
| `narrator` | 漫威联动 · 军装光头讲解师 |
| `antman` | 漫威联动 · 蚁人 |

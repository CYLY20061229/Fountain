# Music Fountain Rhythm Game MVP

这是一个数据驱动的 Call & Response 音乐游戏 MVP。当前规则是三根喷泉与 Tap，但核心只认识 `targetId`、歌曲时间、Phrase 和 Note Action，不把 Low/Mid/High 当作底层规则。

## 立即运行

场景与引用已生成并加入 Build Settings。唯一缺失的是版权安全的测试音频：

1. 把一段 30–45 秒的 `.wav` 或 `.ogg` 放入 `Assets/MusicFountain/Audio/`。
2. 在 Project 窗口选中 `Assets/MusicFountain/ScriptableObjects/SampleSongDefinition.asset`。
3. 将音频拖到 Inspector 的 `Audio Clip` 字段。
4. 保持 `Bpm = 90`、`Song Offset Seconds = 0`，除非音频和示例谱面使用了别的时间约定。
5. 打开 `Assets/MusicFountain/Scenes/MusicFountainMVP.unity`，进入 Play Mode，点击 `START`。

示例谱面的准确音频段落约定见 `Assets/MusicFountain/Audio/PLACE_TEST_AUDIO_HERE.md`。Response 段应留出玩家演奏空间；Call 段的音频负责真正演奏待记忆旋律。

## 文件结构

```text
Assets/
├── TextMesh Pro/                         # 官方 Essential Resources
└── MusicFountain/
    ├── Audio/                            # 测试音频放置位置与说明
    ├── Charts/sample_call_response.json  # 90 BPM 示例谱面
    ├── Materials/                        # 简易水面、池体、水柱、Ripple
    ├── Prefabs/                          # 预留给后续喷泉 Prefab
    ├── Scenes/MusicFountainMVP.unity
    ├── ScriptableObjects/
    │   ├── SampleSongDefinition.asset
    │   ├── SampleLevelDefinition.asset
    │   ├── ThreeFountainLayout.asset
    │   ├── DefaultJudgement.asset
    │   ├── DefaultFountainVisual.asset
    │   ├── MusicFountainURP.asset
    │   └── MusicFountainRenderer.asset
    ├── Scripts/
    │   ├── Audio/       DspSongClock, SongPlaybackController
    │   ├── Charts/      JSON DTO、加载校验、RuntimeChart
    │   ├── Config/      Song/Level/Layout/Judgement/Visual 配置
    │   ├── Gameplay/    Session、Phrase、Judge、Score、Result
    │   ├── Input/       IRhythmInputSource、PointerFountainInput
    │   ├── Fountain/    FountainTarget、FountainVisual
    │   ├── UI/          Start/HUD/Phase/Result/Debug HUD
    │   └── Editor/      一键生成/刷新可玩场景
    └── Tests/Editor/    beat 换算与 Chart 加载测试
```

## 核心模块

- `DspSongClock`：唯一 authoritative song clock。歌曲时间严格为 `AudioSettings.dspTime - scheduledDspStart`。
- `SongPlaybackController`：通过 `AudioSource.PlayScheduled` 安排歌曲，持有本局的 DSP 时钟。
- `SongDefinition`：AudioClip、BPM、Offset、曲名、作者；提供 beat/seconds 双向换算，并预留 tempo changes。
- `ChartLoader`：校验 JSON，按 SongDefinition 把 beat 编译成 RuntimeChart；不存在 Low/Mid/High 枚举假设。
- `PhraseController`：根据 DSP song time 驱动 Listen → Transition → Response → Completed。
- `JudgeSystem`：匹配尚未判定且最近的 Tap；正确目标给 Perfect/Good，错误目标消费 Note，过窗自动 Miss。
- `ScoreSystem`：独立计算分数、Combo、Accuracy 与统计，不参与 timing 匹配。
- `IRhythmInputSource`：Gameplay 的设备边界；当前 Pointer 实现同时覆盖 Input System 的鼠标和触摸 Pointer。
- `FountainTarget`：稳定 `targetId` 与点击区域；Scene Gizmo 显示 ID 和 Collider。
- `FountainVisual`：只接受 Active/Perfect/Good/Wrong/Miss 语义，负责柱高、颜色、Splash、Ripple，不决定 Gameplay。
- `GameSessionController`：Scene composition root，连接事件和模块，但不实现时钟、判定、计分或粒子细节。

## 调节手感

### 喷泉动画

选中 `Assets/MusicFountain/ScriptableObjects/DefaultFountainVisual.asset`：

- `Idle Height` / `Hit Height`：水柱基础与击中高度。
- `Rise Duration` / `Fall Duration`：上升与回落速度。
- `Perfect Scale Multiplier` / `Good Scale Multiplier`：判定表现差异。
- `Splash Amount`：Perfect/Good 粒子数量。
- `Ripple Size`：击中时底部扩散大小。
- `Animation Curve`：水柱上升与下降手感。

`SampleLevelDefinition > Visuals` 指向这份资产，运行时会配置所有 FountainVisual，无需逐根修改。

### 判定与分数

选中 `Assets/MusicFountain/ScriptableObjects/DefaultJudgement.asset`：

- `Perfect Window Ms`：默认 80。
- `Good Window Ms`：默认 160。
- `Miss Window Ms`：默认 160，Inspector 校验会确保不小于 Good。
- `Global Input Offset Ms`：也可在游戏 HUD 的 -300～+300 ms Slider 调整。
- `Perfect Score` / `Good Score`：默认 100 / 60。

修改 Perfect 范围只改 `Perfect Window Ms`，不需要改 JudgeSystem。

## 增加第四根 Fountain

1. 在场景 Hierarchy 复制一个现有 Fountain 根对象，例如 `HIGH Fountain`。
2. 改名，例如 `VERY HIGH Fountain`，移动其 Transform 到新位置。
3. 在根对象的 `FountainTarget` 中把 `Target Id` 改为唯一值，例如 `very_high`。
4. 调整根对象 `BoxCollider` 的 `Center` / `Size`；Scene View Gizmo 会显示点击区和 ID。
5. 在 `Game Systems > GameSessionController > Fountains` 数组增大 Size，将新 FountainTarget 拖到新增元素。
6. 选中 `ThreeFountainLayout.asset`，在 `Fountains` 数组增加相同 `targetId`、显示名和位置（也可另建 `FountainLayout` 并赋给 Level）。
7. 在 JSON 的 Note 中使用 `"targetId": "very_high"`。JudgeSystem 和输入代码无需改动。

如果使用 `Tools > Music Fountain > Create or Refresh MVP Scene`，当前生成器会恢复示例三喷泉场景；自定义布局后不要用它覆盖场景，或先扩展生成器的数据化场景部分。

## 制作第二首歌曲

1. 把第二个 AudioClip 放进 `Assets/MusicFountain/Audio/`。
2. Project 窗口右键 `Create > Music Fountain > Song Definition`；填写 Audio Clip、BPM、Song Offset Seconds、Song Name、Artist。
3. 复制示例 JSON 到 `Assets/MusicFountain/Charts/`，修改 Phrase 窗口和 Note beat/targetId。Note 必须位于该 Phrase 的 response 区间。
4. Project 窗口右键 `Create > Music Fountain > Level Definition`。
5. 新 Level 的 `Song` 指向新 SongDefinition，`Chart Json` 指向新 JSON；`Fountain Layout`、`Judgement`、`Visuals` 可复用或替换。
6. 在同一个 `MusicFountainMVP` 场景中选中 `Game Systems`，将 `GameSessionController > Level` 改为新 LevelDefinition。无需复制 Scene。

## 场景引用明细

生成场景已经完成以下 wiring；若要手工重建，可逐项核对：

- `Game Systems`
  - `AudioSource`：`Play On Awake` 关闭。
  - `SongPlaybackController`：使用同对象 AudioSource。
  - `PhraseController`、`JudgeSystem`、`ScoreSystem`：独立组件。
  - `PointerFountainInput > Raycast Camera` → `Main Camera`。
  - `PointerFountainInput > Playback` → `Game Systems` 上的 `SongPlaybackController`。
  - `GameSessionController > Level` → `SampleLevelDefinition.asset`。
  - `Playback / Phrases / Judge / Score / Pointer Input` → 同对象相应组件。
  - `Fountains[0..2]` → `LOW Fountain`、`MID Fountain`、`HIGH Fountain` 的 FountainTarget。
  - `Start Panel / Gameplay Hud / Phase Indicator / Result Panel / Debug Hud` → `UI` 对象上相应组件。
- 每个 `LOW/MID/HIGH Fountain`
  - 根对象：`BoxCollider` + `FountainTarget` + `FountainVisual`。
  - `FountainTarget > Target Id` 分别为 `low`、`mid`、`high`。
  - `FountainTarget > Visual` → 同根对象 FountainVisual。
  - `FountainVisual > Water Column` → 子对象 `Water Column` Transform。
  - `Water Renderer` → `Water Column` Renderer。
  - `Splash` → 子对象 `Splash` ParticleSystem。
  - `Ripple` → 子对象 `Ripple` Transform。
  - Visual Config 不需在场景逐项填；Session 从 LevelDefinition 统一注入。
- `UI`
  - `GameplayHUD` → Score、Combo、Input Offset Slider、Offset Label。
  - `PhaseIndicator > Label` → Phase TMP Text。
  - `StartPanel > Root` → Start Screen；`Start Button` → START Button。
  - `ResultPanel > Root` → Result Screen；`Summary` → Summary TMP Text；`Replay Button` → REPLAY Button。
  - `DebugHud > Root/Text` → Debug HUD 面板和 TMP Text；`Playback/Phrases/Judge` → Game Systems 相应组件。
- `EventSystem`：`EventSystem` + `InputSystemUIInputModule`。
- Project Settings：Active Input Handling 使用 Input System；Graphics/Quality 指向 `MusicFountainURP.asset`。

调试 HUD 默认关闭。选中 `UI > DebugHud`（组件位于 UI 根对象），勾选 `Visible` 即可显示 DSP、Song Time、Beat、Phrase、State、Next Note 和最后判定信息。

## Chart 格式

当前支持 `Tap` Gameplay；`Hold` 和 `Slide` 可被数据枚举解析，但 JudgeSystem 暂不处理它们。示例：

```json
{
  "version": 1,
  "phrases": [{
    "id": "phrase_01",
    "callStartBeat": 4,
    "callEndBeat": 8,
    "responseStartBeat": 9,
    "responseEndBeat": 13,
    "notes": [
      { "beat": 9, "targetId": "low", "action": "tap", "duration": 0 }
    ]
  }]
}
```

CALL 阶段没有任何目标视觉事件；LISTEN 与非答案性的环境画面是唯一提示。ECHO 阶段也不展示 Note、箭头或下一拍位置。

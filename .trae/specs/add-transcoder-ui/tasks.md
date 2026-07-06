# Tasks

- [x] Task 1: 创建 FFmpeg 引擎封装层
  - [ ] 新建 `Services/FFmpegService.cs`：封装 ffmpeg/ffprobe 进程调用
  - [ ] 实现 `GetMediaInfoAsync(string filePath)` 方法：调用 ffprobe 解析 JSON 输出
  - [ ] 实现 `TranscodeAsync(string input, string output, string arguments, Action<string> onProgress)` 方法
  - [ ] 实现 FFmpeg 路径检测与配置存储（用户设置中可修改路径）
  - [ ] 定义 `MediaInfo` 数据模型类（含编码器、分辨率、码率、时长等字段）

- [x] Task 2: 创建数据模型与 ViewModel 基础结构
  - [ ] 新建 `Models/MediaFileItem.cs`：文件条目模型（路径、状态、进度、参数配置）
  - [ ] 新建 `Models/TranscodePreset.cs`：预设参数模型
  - [ ] 新建 `ViewModels/MainViewModel.cs`：主窗口 ViewModel（文件集合、选中项、命令绑定）
  - [ ] 新建 `ViewModels/RelayCommand.cs`：通用 ICommand 实现
  - [ ] 配置依赖注入，在 App.xaml.cs 中注册 Service 与 ViewModel

- [x] Task 3: 构建主窗口布局（三大区域）
  - [ ] 重构 `MainWindow.xaml`：左侧文件列表、右侧参数面板、底部日志输出
  - [ ] 文件列表区域：使用 DataGrid，支持多选、右键菜单（移除、清空已完成）
  - [ ] 参数面板区域：输出格式、编码器、分辨率、码率、帧率、CRF、音频参数等控件
  - [ ] 日志面板区域：只读多行文本框，自动滚动，错误行红色高亮

- [x] Task 4: 实现文件管理功能
  - [ ] "添加文件"按钮与 OpenFileDialog 集成，支持多选视频/音频文件
  - [ ] 添加文件时自动调用 FFmpegService 加载元信息
  - [ ] 实现文件列表中的右键菜单（移除选中、清空已完成）
  - [ ] 实现拖拽添加文件（支持从资源管理器拖入）

- [x] Task 5: 实现参数配置面板功能
  - [ ] 输出格式 ComboBox（MP4/MKV/AVI/MOV/WebM 等）
  - [ ] 视频编码器 ComboBox，根据选中格式动态过滤
  - [ ] 分辨率预设 ComboBox + 自定义宽高输入
  - [ ] 码率模式切换（CBR/VBR/CRF）
  - [ ] 码率/CRF 滑块与数值输入联动
  - [ ] 帧率 ComboBox（保持原帧率/24/25/30/60）
  - [ ] 音频编码器与音频码率配置
  - [ ] 预设管理：预设下拉选择 + "保存当前为预设"功能

- [x] Task 6: 实现转码任务执行引擎
  - [ ] "全部转码"按钮：按队列顺序串行执行所有待处理任务
  - [ ] 单个任务进度回调：解析 ffmpeg stderr 输出，更新进度百分比
  - [ ] 任务状态管理：等待中、进行中、已完成、失败
  - [ ] 单个任务右键"重试"功能
  - [ ] 支持中途取消当前任务（CancellationToken）

- [x] Task 7: 日志与通知功能
  - [ ] 日志面板实时显示 ffmpeg 输出流
  - [ ] 错误行红色高亮（匹配 "error" 关键字）
  - [ ] 全部任务完成后弹出 MessageBox 通知（统计成功/失败数量）
  - [ ] "打开输出目录"按钮

- [x] Task 8: FFmpeg 路径设置
  - [ ] 新建 `Views/SettingsWindow.xaml`：设置窗口
  - [ ] FFmpeg 路径文本框 + 浏览按钮
  - [ ] 自动检测 PATH 中是否有 ffmpeg/ffprobe
  - [ ] 首次启动时若未检测到 FFmpeg 则引导用户设置

# Task Dependencies
- Task 2 依赖 Task 1（需要 MediaInfo 模型和 FFmpegService）
- Task 3 依赖 Task 2（需要 ViewModel 绑定）
- Task 4、Task 5、Task 6、Task 7 均依赖 Task 3（需要 UI 布局）
- Task 6 依赖 Task 1 和 Task 4（需要 FFmpegService 和文件列表）
- Task 8 独立，可与其他 Task 并行

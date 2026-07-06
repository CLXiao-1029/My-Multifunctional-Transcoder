# 多功能转码器 (My Multifunctional Transcoder)

基于 FFmpeg 的 Windows 桌面端媒体文件转码工具，使用 WPF (.NET 10.0) 构建，提供可视化的转码参数配置与批量处理能力。

## 功能特性

- **可视化参数配置** — 无需记忆命令行，通过界面调整编码器、码率、分辨率、帧率、CRF 等参数
- **批量处理** — 支持批量添加文件，队列式串行转码，实时显示进度与状态
- **参数预设** — 内置多种常用预设，支持一键应用和自定义保存
- **实时日志** — 转码过程日志实时输出，错误信息高亮显示
- **拖拽添加** — 支持拖拽文件到窗口快速添加到文件列表
- **多种格式** — 支持 MP4、MKV、AVI、MOV、WebM 等常见媒体格式

## 系统要求

- Windows 10/11
- [.NET 10.0 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)
- [FFmpeg](https://ffmpeg.org/download.html)（需安装并配置）

## 快速开始

### 1. 安装 FFmpeg

下载 FFmpeg 并确保 `ffmpeg.exe` 和 `ffprobe.exe` 可用。程序会自动检测以下位置：

- 系统 PATH 环境变量
- `C:\ffmpeg\bin`
- `C:\Program Files\ffmpeg\bin`

也可以在应用内通过 **设置** 手动指定 FFmpeg 路径。

### 2. 构建项目

```bash
dotnet build
```

### 3. 运行

```bash
dotnet run --project "My Multifunctional Transcoder"
```

## 使用说明

1. **添加文件** — 点击"添加文件"或拖拽媒体文件到窗口
2. **配置参数** — 在右侧参数面板中选择输出格式、编码器、分辨率、码率模式等
3. **（可选）应用预设** — 从预设下拉列表选择，一键填充所有参数
4. **开始转码** — 点击"全部转码"，队列中的文件将依次处理
5. **查看结果** — 转码完成后可通过"打开输出目录"跳转到目标文件夹

## 项目结构

```
My Multifunctional Transcoder/
├── Converters/          # WPF 值转换器
├── Models/              # 数据模型（文件项、媒体信息、预设）
├── Services/            # FFmpeg 进程封装服务
├── ViewModels/          # MVVM ViewModel 层
├── Views/               # 附加窗口（设置、消息弹窗）
├── MainWindow.xaml      # 主界面布局
├── MainWindow.xaml.cs   # 主界面逻辑
└── App.xaml             # 应用入口
```

## 技术栈

- **框架**: .NET 10.0 / WPF
- **架构**: MVVM
- **转码引擎**: FFmpeg（通过进程调用）
- **依赖**: System.Configuration.ConfigurationManager

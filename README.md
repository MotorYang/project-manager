# Project Manager - 项目管理工具

一个基于 C# + Avalonia MVVM 架构的现代化项目管理工具，专为 Windows 平台设计。

## 功能特性

### 🎨 卡通风格 UI
- 现代化、友好的卡通风格界面设计
- 无边框窗口设计，自定义标题栏
- 圆角卡片、柔和阴影、丰富色彩
- 流畅的交互动画和过渡效果
- 优化的 hover 样式（按钮、输入框、卡片）
- 可拖动的自定义标题栏
- 窗口控制按钮（最小化、最大化、关闭）

### 📁 项目管理
- 添加和管理本地项目
- 项目列表展示，支持搜索
- 项目信息（名称、路径、描述）
- 自动记录最后访问时间
- 彩色图标标识

### 📝 Markdown 文档库
- 为每个项目创建独立的文档库
- Markdown 格式文档编辑
- 文档列表管理
- 实时保存文档内容

### 🔧 Git 集成 (LibGit2Sharp)
- 查看当前分支信息
- 显示工作目录状态（是否有修改）
- 查看最新提交信息
- 显示已修改、新增、删除的文件列表
- 一键刷新 Git 状态

### 💾 磁盘占用分析
- 分析项目文件夹的磁盘使用情况
- 按文件类型统计（扩展名、数量、大小、百分比）
- 显示最大的文件夹
- 可视化进度条展示占用比例
- 自动跳过 .git、node_modules、bin、obj 等目录

### 🖥️ 集成终端
- 一键在项目路径下打开终端
- 支持 Windows Terminal、PowerShell、CMD
- 快速访问项目命令行

### 🔒 敏感信息管理
- AES-256 加密存储敏感信息
- 支持多种凭证类型：
  - 数据库连接信息
  - Redis 连接信息
  - 管理面板账号
  - API 密钥
  - 其他自定义信息
- 查看时需要输入密码验证
- 安全的密码派生算法 (RFC2898)

## 技术栈

- **框架**: .NET 9.0
- **UI**: Avalonia 11.3.10
- **MVVM**: CommunityToolkit.Mvvm 8.2.1
- **Git 集成**: LibGit2Sharp 0.30.0
- **Markdown**: Markdig 0.37.0
- **编辑器**: AvaloniaEdit 0.10.12
- **数据序列化**: Newtonsoft.Json 13.0.3

## 项目结构

```
project-manager/
├── Models/                  # 数据模型
│   ├── ProjectModel.cs
│   ├── DocumentModel.cs
│   ├── CredentialModel.cs
│   ├── GitStatusModel.cs
│   └── DiskUsageModel.cs
├── Services/                # 服务层
│   ├── ProjectService.cs
│   ├── DocumentService.cs
│   ├── CredentialService.cs
│   ├── GitService.cs
│   ├── FileSystemService.cs
│   ├── TerminalService.cs
│   └── EncryptionService.cs
├── ViewModels/              # 视图模型
│   ├── MainWindowViewModel.cs
│   ├── ProjectDetailViewModel.cs
│   └── ViewModelBase.cs
├── Views/                   # 视图
│   ├── MainWindow.axaml
│   ├── ProjectDetailView.axaml
│   └── AddProjectDialog.axaml
├── Styles/                  # 样式
│   └── CartoonTheme.axaml
└── Converters/              # 值转换器
    └── InitialConverter.cs
```

## 构建和运行

### 前置要求
- .NET 9.0 SDK
- Windows 10/11

### 构建项目
```bash
dotnet build
```

### 运行项目
```bash
dotnet run
```

### 发布项目
```bash
dotnet publish -c Release -r win-x64 --self-contained
```

## 使用说明

### 添加项目
1. 点击主界面的 "+ Add Project" 按钮
2. 输入项目名称
3. 选择项目文件夹路径
4. 可选：添加项目描述
5. 点击 "Add Project" 完成添加

### 查看项目详情
1. 在主界面点击项目卡片的 "Open" 按钮
2. 查看项目的各个功能标签页：
   - **Documents**: 管理 Markdown 文档
   - **Git Status**: 查看 Git 仓库状态
   - **Disk Usage**: 分析磁盘占用
   - **Credentials**: 管理敏感信息

### 管理文档
1. 在 Documents 标签页点击 "+" 创建新文档
2. 在左侧列表选择文档
3. 在右侧编辑器编辑内容
4. 点击 "Save" 保存更改

### 查看 Git 状态
1. 切换到 Git Status 标签页
2. 自动加载 Git 信息
3. 点击 "Refresh" 刷新状态

### 分析磁盘占用
1. 切换到 Disk Usage 标签页
2. 点击 "Analyze" 开始分析
3. 查看总大小、文件类型分布、最大文件夹

### 管理敏感信息
1. 在 Credentials 标签页点击 "+ Add Credential"
2. 输入凭证信息
3. 设置加密密码
4. 查看时需要输入正确的密码

## 数据存储

项目数据存储在：
```
%APPDATA%/ProjectManager/projects.json
```

所有敏感信息都使用 AES-256 加密，密码不会被存储。

## 安全性

- 敏感信息使用 AES-256 CBC 模式加密
- 使用 RFC2898 (PBKDF2) 派生加密密钥
- 每个凭证使用独立的随机盐值和初始化向量
- 密码验证失败时不会泄露任何信息

## 待改进功能

- [ ] Markdown 实时预览
- [ ] Git 提交和推送功能
- [ ] 文档全文搜索
- [ ] 项目标签和分类
- [ ] 数据导出和备份
- [ ] 主题切换（暗色模式）
- [ ] 多语言支持

## 许可证

MIT License

## 作者

由 Claude AI 辅助开发

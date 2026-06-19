# 学生信息管理系统

## How to Run

```bash
docker-compose up -d --build
```

## Services

| 服务 | 地址 |
|------|------|
| 前端 | http://localhost:8081 |
| 后端 API | http://localhost:5000 |
| Swagger 文档 | http://localhost:5000/swagger |

## 测试账号

- 用户名：admin
- 密码：admin123

## 题目内容

利用C#开发一个学生信息管理系统。要求：1.用户可以通过用户名密码登录系统；2.登录成功后可新增、查找、修改、删除学生信息（姓名、学号、手机号、备注等）；3.界面美观，操作逻辑合理。额外功能的实现：例如登录验证码功能，允许新用户注册、存到二进制文件中等等。

额外功能：
- 登录验证码功能
- 允许新用户注册（需管理员审核）
- 数据存储到二进制文件中

---

## 项目介绍

基于 ASP.NET Core 8 + Vue 3 + Element Plus 的学生信息管理系统，数据存储采用二进制文件。

## 功能特性

- 用户登录/注册（含验证码）
- 新用户注册需管理员审核
- JWT 身份认证
- 学生信息管理（增删改查）
- 用户管理（角色区分：管理员/普通用户）
- 操作日志记录
- 响应式 UI 设计（支持移动端）
- 数据持久化到二进制文件
- 密码 BCrypt 加密存储

## 技术栈

### 后端
- ASP.NET Core 8
- JWT 认证
- BCrypt 密码加密
- 二进制文件数据存储

### 前端
- Vue 3
- Vite 5
- Element Plus
- Pinia
- Vue Router
- Axios

## 项目结构

```
├── backend/                      # 后端项目
│   └── StudentManagement/
│       ├── Controllers/          # API 控制器
│       ├── Services/             # 业务逻辑层
│       ├── Models/               # 数据模型
│       ├── DTOs/                 # 数据传输对象
│       ├── Data/                 # 数据存储
│       │   └── Store/            # 二进制数据文件目录
│       ├── Middleware/           # 中间件
│       ├── Utils/                # 工具类
│       └── Exceptions/           # 自定义异常
├── frontend-admin/               # 前端项目
│   └── src/
│       ├── api/                  # API 请求
│       ├── views/                # 页面组件
│       ├── layouts/              # 布局组件
│       ├── router/               # 路由配置
│       ├── stores/               # 状态管理
│       └── utils/                # 工具函数
└── docker-compose.yml            # Docker 编排文件
```

## 数据存储

系统使用二进制文件存储数据，文件位于 `Data/Store/` 目录：

- `users.dat` - 用户数据
- `students.dat` - 学生数据
- `logs.dat` - 操作日志

## 本地开发

### 后端启动

```bash
cd backend/StudentManagement
dotnet restore
dotnet run
```

### 前端启动

```bash
cd frontend-admin
npm install
npm run dev
```

## API 接口

| 模块 | 接口 | 方法 | 说明 |
|------|------|------|------|
| 认证 | /api/auth/captcha | GET | 获取验证码 |
| 认证 | /api/auth/login | POST | 用户登录 |
| 认证 | /api/auth/register | POST | 用户注册 |
| 学生 | /api/student | GET | 学生列表 |
| 学生 | /api/student/{id} | GET | 学生详情 |
| 学生 | /api/student | POST | 新增学生 |
| 学生 | /api/student/{id} | PUT | 修改学生 |
| 学生 | /api/student/{id} | DELETE | 删除学生 |
| 用户 | /api/user | GET | 用户列表 |
| 用户 | /api/user/{id} | GET | 用户详情 |
| 用户 | /api/user | POST | 新增用户 |
| 用户 | /api/user/{id} | PUT | 修改用户 |
| 用户 | /api/user/{id} | DELETE | 删除用户 |
| 用户 | /api/user/{id}/reset-password | PUT | 重置密码 |
| 日志 | /api/operationlog | GET | 操作日志列表 |

## 注意事项

1. 首次启动后端会自动创建默认管理员账号
2. 生产环境请修改 JWT Secret
3. 验证码有效期为 5 分钟
4. admin 用户不能被删除、禁用或修改角色
5. 新注册用户需要管理员审核后才能登录

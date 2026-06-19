<template>
  <div class="page-container">
    <!-- 搜索区域 -->
    <div class="search-form">
      <el-form :model="queryParams" @submit.prevent="handleSearch">
        <el-row :gutter="16">
          <el-col :xs="24" :sm="8" :md="6">
            <el-form-item label="关键字">
              <el-input v-model="queryParams.keyword" placeholder="用户名/昵称/邮箱" clearable />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="8" :md="6">
            <el-form-item label="状态">
              <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 100%">
                <el-option label="启用" :value="1" />
                <el-option label="禁用" :value="0" />
                <el-option label="待审核" :value="2" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="8" :md="6" class="search-btns">
            <el-button type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>查询
            </el-button>
          </el-col>
        </el-row>
      </el-form>
    </div>

    <!-- 内容区域 -->
    <div class="content-card">
      <div class="table-header">
        <el-button type="primary" @click="handleAdd">
          <el-icon><Plus /></el-icon>新增用户
        </el-button>
      </div>

      <!-- 桌面端表格 -->
      <el-table v-if="!isMobile" :data="tableData" v-loading="loading" stripe border>
        <el-table-column prop="username" label="用户名" min-width="100" />
        <el-table-column prop="nickname" label="昵称" min-width="100" />
        <el-table-column prop="email" label="邮箱" min-width="150" show-overflow-tooltip />
        <el-table-column prop="phone" label="手机号" min-width="120" />
        <el-table-column prop="role" label="角色" width="90">
          <template #default="{ row }">
            <el-tag :type="row.role === 1 ? 'warning' : 'info'" size="small">
              {{ row.roleText }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="status" label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : row.status === 2 ? 'warning' : 'danger'" size="small">
              {{ row.statusText }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createdAt" label="创建时间" min-width="150">
          <template #default="{ row }">
            {{ formatDate(row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="220" fixed="right" align="center">
          <template #default="{ row }">
            <el-button v-if="row.status === 2" type="success" link size="small" @click="handleApprove(row)">审核</el-button>
            <el-button type="primary" link size="small" @click="handleEdit(row)" :disabled="row.status === 2">编辑</el-button>
            <el-button type="warning" link size="small" @click="handleResetPassword(row)" :disabled="row.status === 2">重置</el-button>
            <el-button type="danger" link size="small" @click="handleDelete(row)" :disabled="row.username === 'admin'">删除</el-button>
          </template>
        </el-table-column>
      </el-table>

      <!-- 移动端卡片列表 -->
      <div v-else class="card-list" v-loading="loading">
        <div v-if="tableData.length === 0" class="empty-tip">暂无数据</div>
        <div v-for="item in tableData" :key="item.id" class="card-item">
          <div class="card-header">
            <span class="card-title">{{ item.username }}</span>
            <el-tag size="small" :type="item.status === 1 ? 'success' : item.status === 2 ? 'warning' : 'danger'">
              {{ item.statusText }}
            </el-tag>
          </div>
          <div class="card-body">
            <div class="card-row">
              <span class="label">昵称</span>
              <span class="value">{{ item.nickname || '-' }}</span>
            </div>
            <div class="card-row">
              <span class="label">邮箱</span>
              <span class="value">{{ item.email || '-' }}</span>
            </div>
            <div class="card-row">
              <span class="label">手机号</span>
              <span class="value">{{ item.phone || '-' }}</span>
            </div>
            <div class="card-row">
              <span class="label">角色</span>
              <span class="value">
                <el-tag :type="item.role === 1 ? 'warning' : 'info'" size="small">{{ item.roleText }}</el-tag>
              </span>
            </div>
            <div class="card-row">
              <span class="label">创建时间</span>
              <span class="value">{{ formatDate(item.createdAt) }}</span>
            </div>
          </div>
          <div class="card-footer">
            <el-button v-if="item.status === 2" type="success" size="small" @click="handleApprove(item)">审核</el-button>
            <el-button type="primary" size="small" @click="handleEdit(item)" :disabled="item.status === 2">编辑</el-button>
            <el-button type="warning" size="small" @click="handleResetPassword(item)" :disabled="item.status === 2">重置</el-button>
            <el-button type="danger" size="small" @click="handleDelete(item)" :disabled="item.username === 'admin'">删除</el-button>
          </div>
        </div>
      </div>

      <!-- 分页 -->
      <div class="pagination-container">
        <el-pagination
          v-model:current-page="queryParams.pageIndex"
          v-model:page-size="queryParams.pageSize"
          :page-sizes="[10, 20, 50, 100]"
          :total="total"
          :layout="isMobile ? 'prev, pager, next' : 'total, sizes, prev, pager, next, jumper'"
          :small="isMobile"
          @size-change="fetchData"
          @current-change="fetchData"
        />
      </div>
    </div>

    <!-- 新增对话框 -->
    <el-dialog v-model="addDialogVisible" title="新增用户" :width="isMobile ? '95%' : '500px'" destroy-on-close @close="resetAddForm">
      <el-form ref="addFormRef" :model="addForm" :rules="addRules" label-width="80px" autocomplete="off">
        <el-form-item label="用户名" prop="username">
          <el-input v-model="addForm.username" placeholder="请输入用户名" autocomplete="new-username" />
        </el-form-item>
        <el-form-item label="密码" prop="password">
          <el-input v-model="addForm.password" type="password" placeholder="请输入密码" show-password autocomplete="new-password" />
        </el-form-item>
        <el-form-item label="角色" prop="role">
          <el-select v-model="addForm.role" placeholder="请选择角色" style="width: 100%">
            <el-option label="普通用户" :value="0" />
            <el-option label="管理员" :value="1" />
          </el-select>
        </el-form-item>
        <el-form-item label="昵称" prop="nickname">
          <el-input v-model="addForm.nickname" placeholder="请输入昵称" autocomplete="off" />
        </el-form-item>
        <el-form-item label="邮箱" prop="email">
          <el-input v-model="addForm.email" placeholder="请输入邮箱" autocomplete="off" />
        </el-form-item>
        <el-form-item label="手机号" prop="phone">
          <el-input v-model="addForm.phone" placeholder="请输入手机号" autocomplete="off" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-radio-group v-model="addForm.status">
            <el-radio :value="1">启用</el-radio>
            <el-radio :value="0">禁用</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="addDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleAddSubmit">确定</el-button>
      </template>
    </el-dialog>

    <!-- 编辑对话框 -->
    <el-dialog v-model="editDialogVisible" title="编辑用户" :width="isMobile ? '95%' : '500px'" destroy-on-close @close="resetEditForm">
      <el-form ref="editFormRef" :model="editForm" :rules="editRules" label-width="80px" autocomplete="off">
        <el-form-item label="用户名">
          <el-input v-model="editForm.username" disabled autocomplete="off" />
        </el-form-item>
        <el-form-item label="角色" prop="role">
          <el-select v-model="editForm.role" placeholder="请选择角色" :disabled="editForm.username === 'admin'" style="width: 100%">
            <el-option label="普通用户" :value="0" />
            <el-option label="管理员" :value="1" />
          </el-select>
        </el-form-item>
        <el-form-item label="昵称" prop="nickname">
          <el-input v-model="editForm.nickname" placeholder="请输入昵称" autocomplete="off" />
        </el-form-item>
        <el-form-item label="邮箱" prop="email">
          <el-input v-model="editForm.email" placeholder="请输入邮箱" autocomplete="off" />
        </el-form-item>
        <el-form-item label="手机号" prop="phone">
          <el-input v-model="editForm.phone" placeholder="请输入手机号" autocomplete="off" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-radio-group v-model="editForm.status" :disabled="editForm.username === 'admin'">
            <el-radio :value="1">启用</el-radio>
            <el-radio :value="0">禁用</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="editDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleEditSubmit">确定</el-button>
      </template>
    </el-dialog>

    <!-- 审核对话框 -->
    <el-dialog v-model="approveDialogVisible" title="用户审核" :width="isMobile ? '95%' : '400px'" destroy-on-close>
      <div class="approve-info">
        <p><span class="label">用户名：</span>{{ approveUser?.username }}</p>
        <p><span class="label">昵称：</span>{{ approveUser?.nickname || '-' }}</p>
        <p><span class="label">邮箱：</span>{{ approveUser?.email || '-' }}</p>
        <p><span class="label">注册时间：</span>{{ formatDate(approveUser?.createdAt) }}</p>
      </div>
      <template #footer>
        <el-button @click="approveDialogVisible = false">取消</el-button>
        <el-button type="danger" :loading="submitLoading" @click="handleApproveReject">不通过</el-button>
        <el-button type="success" :loading="submitLoading" @click="handleApprovePass">通过</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, onUnmounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getUserList, createUser, updateUser, deleteUser, resetPassword } from '@/api/user'
import { phoneRules, emailRules } from '@/utils/validators'

const loading = ref(false)
const submitLoading = ref(false)
const tableData = ref([])
const total = ref(0)
const addDialogVisible = ref(false)
const editDialogVisible = ref(false)
const approveDialogVisible = ref(false)
const approveUser = ref(null)
const editingId = ref(null)
const isMobile = ref(false)

function checkMobile() {
  isMobile.value = window.innerWidth < 768
}

const queryParams = reactive({
  keyword: '',
  status: null,
  pageIndex: 1,
  pageSize: 10
})

const addForm = ref({
  username: '',
  password: '',
  nickname: '',
  email: '',
  phone: '',
  role: 0,
  status: 1
})

const editForm = ref({
  username: '',
  nickname: '',
  email: '',
  phone: '',
  role: 0,
  status: 1
})

const addFormRef = ref(null)
const editFormRef = ref(null)

const addRules = {
  username: [
    { required: true, message: '用户名不能为空', trigger: 'blur' },
    { min: 2, max: 50, message: '用户名长度必须在2-50个字符之间', trigger: 'blur' },
    { pattern: /^[a-zA-Z0-9_]+$/, message: '用户名只能包含字母、数字和下划线', trigger: 'blur' }
  ],
  password: [
    { required: true, message: '密码不能为空', trigger: 'blur' },
    { min: 6, max: 100, message: '密码长度必须在6-100个字符之间', trigger: 'blur' }
  ],
  nickname: [
    { max: 50, message: '昵称长度不能超过50个字符', trigger: 'blur' }
  ],
  email: emailRules,
  phone: phoneRules
}

const editRules = {
  nickname: [
    { max: 50, message: '昵称长度不能超过50个字符', trigger: 'blur' }
  ],
  email: emailRules,
  phone: phoneRules
}

function formatDate(dateStr) {
  if (!dateStr) return ''
  return new Date(dateStr).toLocaleString('zh-CN')
}

async function fetchData() {
  loading.value = true
  try {
    const res = await getUserList(queryParams)
    tableData.value = res.data.items
    total.value = res.data.total
  } finally {
    loading.value = false
  }
}

function handleSearch() {
  queryParams.pageIndex = 1
  fetchData()
}

function handleReset() {
  queryParams.keyword = ''
  queryParams.status = null
  queryParams.pageIndex = 1
  fetchData()
}

function handleAdd() {
  addForm.value = {
    username: '',
    password: '',
    nickname: '',
    email: '',
    phone: '',
    role: 0,
    status: 1
  }
  addDialogVisible.value = true
}

function handleEdit(row) {
  editingId.value = row.id
  editForm.value = {
    username: row.username,
    nickname: row.nickname,
    email: row.email,
    phone: row.phone,
    role: row.role,
    status: row.status
  }
  editDialogVisible.value = true
}

async function handleDelete(row) {
  await ElMessageBox.confirm(`确定要删除用户 "${row.username}" 吗？`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
  await deleteUser(row.id)
  ElMessage.success('删除成功')
  fetchData()
}

async function handleResetPassword(row) {
  await ElMessageBox.confirm(`确定要重置用户 "${row.username}" 的密码为 123456 吗？`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
  await resetPassword(row.id)
  ElMessage.success('密码重置成功')
}

async function handleApprove(row) {
  approveUser.value = row
  approveDialogVisible.value = true
}

async function handleApprovePass() {
  submitLoading.value = true
  try {
    await updateUser(approveUser.value.id, { status: 1 })
    ElMessage.success('审核通过')
    approveDialogVisible.value = false
    fetchData()
  } finally {
    submitLoading.value = false
  }
}

async function handleApproveReject() {
  submitLoading.value = true
  try {
    await updateUser(approveUser.value.id, { status: 0 })
    ElMessage.success('已拒绝')
    approveDialogVisible.value = false
    fetchData()
  } finally {
    submitLoading.value = false
  }
}

async function handleAddSubmit() {
  await addFormRef.value.validate()
  submitLoading.value = true
  try {
    // 将空字符串转换为 null，避免后端验证报错
    const data = {
      ...addForm.value,
      nickname: addForm.value.nickname || null,
      email: addForm.value.email || null,
      phone: addForm.value.phone || null
    }
    await createUser(data)
    ElMessage.success('新增成功')
    addDialogVisible.value = false
    fetchData()
  } finally {
    submitLoading.value = false
  }
}

async function handleEditSubmit() {
  await editFormRef.value.validate()
  submitLoading.value = true
  try {
    // 将空字符串转换为 null，避免后端验证报错
    const data = {
      nickname: editForm.value.nickname || null,
      email: editForm.value.email || null,
      phone: editForm.value.phone || null,
      role: editForm.value.role,
      status: editForm.value.status
    }
    await updateUser(editingId.value, data)
    ElMessage.success('修改成功')
    editDialogVisible.value = false
    fetchData()
  } finally {
    submitLoading.value = false
  }
}

function resetAddForm() {
  addFormRef.value?.resetFields()
}

function resetEditForm() {
  editFormRef.value?.resetFields()
}

onMounted(() => {
  checkMobile()
  window.addEventListener('resize', checkMobile)
  fetchData()
})

onUnmounted(() => {
  window.removeEventListener('resize', checkMobile)
})
</script>

<style lang="scss" scoped>
.table-header {
  margin-bottom: 10px;
}

.btn-group {
  width: 100%;
  .el-form-item__content {
    display: flex;
    justify-content: space-between;
  }
}

// 审核信息
.approve-info {
  p {
    margin-bottom: 12px;
    font-size: 14px;
    color: #606266;

    .label {
      color: #909399;
      margin-right: 8px;
    }
  }
}

// 移动端卡片列表
.card-list {
  min-height: 200px;

  .empty-tip {
    text-align: center;
    color: #999;
    padding: 40px 0;
  }

  .card-item {
    background: #fff;
    border: 1px solid #ebeef5;
    border-radius: 4px;
    margin-bottom: 10px;
    overflow: hidden;

    .card-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 10px 12px;
      background: #f5f7fa;
      border-bottom: 1px solid #ebeef5;

      .card-title {
        font-weight: 600;
        font-size: 15px;
      }
    }

    .card-body {
      padding: 10px 12px;

      .card-row {
        display: flex;
        justify-content: space-between;
        padding: 6px 0;
        border-bottom: 1px solid #f0f0f0;

        &:last-child {
          border-bottom: none;
        }

        .label {
          color: #909399;
          font-size: 13px;
        }

        .value {
          color: #303133;
          font-size: 13px;
        }
      }
    }

    .card-footer {
      display: flex;
      justify-content: flex-end;
      gap: 8px;
      padding: 10px 12px;
      border-top: 1px solid #ebeef5;
    }
  }
}
</style>

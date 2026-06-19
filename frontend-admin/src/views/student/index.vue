<template>
  <div class="page-container">
    <!-- 搜索区域 -->
    <div class="search-form">
      <el-form :model="queryParams" @submit.prevent="handleSearch">
        <el-row :gutter="16">
          <el-col :xs="24" :sm="8" :md="6">
            <el-form-item label="关键字">
              <el-input v-model="queryParams.keyword" placeholder="姓名/学号/手机号" clearable />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="8" :md="6">
            <el-form-item label="性别">
              <el-select v-model="queryParams.gender" placeholder="全部" clearable style="width: 100%">
                <el-option label="男" :value="1" />
                <el-option label="女" :value="2" />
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
          <el-icon><Plus /></el-icon>新增学生
        </el-button>
      </div>

      <!-- 桌面端表格 -->
      <el-table v-if="!isMobile" :data="tableData" v-loading="loading" stripe border>
        <el-table-column prop="studentNo" label="学号" min-width="100" />
        <el-table-column prop="name" label="姓名" min-width="80" />
        <el-table-column prop="genderText" label="性别" width="70" />
        <el-table-column prop="phone" label="手机号" min-width="120" />
        <el-table-column prop="email" label="邮箱" min-width="150" show-overflow-tooltip />
        <el-table-column prop="birthDate" label="出生日期" min-width="100" />
        <el-table-column prop="address" label="地址" min-width="150" show-overflow-tooltip />
        <el-table-column prop="remark" label="备注" min-width="120" show-overflow-tooltip />
        <el-table-column prop="createdAt" label="创建时间" min-width="150">
          <template #default="{ row }">
            {{ formatDate(row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="120" fixed="right" align="center">
          <template #default="{ row }">
            <el-button type="primary" link size="small" @click="handleEdit(row)">编辑</el-button>
            <el-button type="danger" link size="small" @click="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>

      <!-- 移动端卡片列表 -->
      <div v-else class="card-list" v-loading="loading">
        <div v-if="tableData.length === 0" class="empty-tip">暂无数据</div>
        <div v-for="item in tableData" :key="item.id" class="card-item">
          <div class="card-header">
            <span class="card-title">{{ item.name }}</span>
            <el-tag size="small" :type="item.gender === 1 ? 'primary' : item.gender === 2 ? 'danger' : 'info'">
              {{ item.genderText }}
            </el-tag>
          </div>
          <div class="card-body">
            <div class="card-row">
              <span class="label">学号</span>
              <span class="value">{{ item.studentNo }}</span>
            </div>
            <div class="card-row">
              <span class="label">手机号</span>
              <span class="value">{{ item.phone || '-' }}</span>
            </div>
            <div class="card-row">
              <span class="label">邮箱</span>
              <span class="value">{{ item.email || '-' }}</span>
            </div>
            <div class="card-row">
              <span class="label">出生日期</span>
              <span class="value">{{ item.birthDate || '-' }}</span>
            </div>
            <div class="card-row">
              <span class="label">地址</span>
              <span class="value">{{ item.address || '-' }}</span>
            </div>
            <div class="card-row">
              <span class="label">备注</span>
              <span class="value">{{ item.remark || '-' }}</span>
            </div>
          </div>
          <div class="card-footer">
            <el-button type="primary" size="small" @click="handleEdit(item)">编辑</el-button>
            <el-button type="danger" size="small" @click="handleDelete(item)">删除</el-button>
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

    <!-- 新增/编辑对话框 -->
    <el-dialog v-model="dialogVisible" :title="dialogTitle" :width="isMobile ? '95%' : '500px'" destroy-on-close @close="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px" autocomplete="off">
        <el-form-item label="学号" prop="studentNo">
          <el-input v-model="form.studentNo" placeholder="请输入学号" autocomplete="off" />
        </el-form-item>
        <el-form-item label="姓名" prop="name">
          <el-input v-model="form.name" placeholder="请输入姓名" autocomplete="off" />
        </el-form-item>
        <el-form-item label="性别" prop="gender">
          <el-radio-group v-model="form.gender">
            <el-radio :value="1">男</el-radio>
            <el-radio :value="2">女</el-radio>
            <el-radio :value="0">未知</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="手机号" prop="phone">
          <el-input v-model="form.phone" placeholder="请输入手机号" autocomplete="off" />
        </el-form-item>
        <el-form-item label="邮箱" prop="email">
          <el-input v-model="form.email" placeholder="请输入邮箱" autocomplete="off" />
        </el-form-item>
        <el-form-item label="出生日期" prop="birthDate">
          <el-date-picker v-model="form.birthDate" type="date" placeholder="选择日期" value-format="YYYY-MM-DD" :disabled-date="disableFutureDate" style="width: 100%" />
        </el-form-item>
        <el-form-item label="地址" prop="address">
          <el-input v-model="form.address" placeholder="请输入地址" autocomplete="off" />
        </el-form-item>
        <el-form-item label="备注" prop="remark">
          <el-input v-model="form.remark" type="textarea" :rows="3" placeholder="请输入备注" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, onUnmounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getStudentList, createStudent, updateStudent, deleteStudent } from '@/api/student'
import { phoneRules, emailRules } from '@/utils/validators'

const loading = ref(false)
const submitLoading = ref(false)
const tableData = ref([])
const total = ref(0)
const dialogVisible = ref(false)
const editingId = ref(null)
const isMobile = ref(false)

const queryParams = reactive({
  keyword: '',
  gender: null,
  pageIndex: 1,
  pageSize: 10
})

const form = ref({
  studentNo: '',
  name: '',
  gender: 0,
  phone: '',
  email: '',
  birthDate: null,
  address: '',
  remark: ''
})

const formRef = ref(null)

const rules = {
  studentNo: [
    { required: true, message: '学号不能为空', trigger: 'blur' },
    { min: 1, max: 50, message: '学号长度必须在1-50个字符之间', trigger: 'blur' },
    { pattern: /^\d+$/, message: '学号只能是数字', trigger: 'blur' }
  ],
  name: [
    { required: true, message: '姓名不能为空', trigger: 'blur' },
    { min: 1, max: 50, message: '姓名长度必须在1-50个字符之间', trigger: 'blur' }
  ],
  gender: [
    { type: 'number', min: 0, max: 2, message: '性别值必须是0、1或2', trigger: 'change' }
  ],
  phone: phoneRules,
  email: emailRules,
  address: [{ max: 255, message: '地址长度不能超过255个字符', trigger: 'blur' }],
  remark: [{ max: 1000, message: '备注长度不能超过1000个字符', trigger: 'blur' }]
}

const dialogTitle = computed(() => (editingId.value ? '编辑学生' : '新增学生'))

function checkMobile() {
  isMobile.value = window.innerWidth < 768
}

function disableFutureDate(date) {
  return date > new Date()
}

function formatDate(dateStr) {
  if (!dateStr) return ''
  return new Date(dateStr).toLocaleString('zh-CN')
}

async function fetchData() {
  loading.value = true
  try {
    const res = await getStudentList(queryParams)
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
  queryParams.gender = null
  queryParams.pageIndex = 1
  fetchData()
}

function handleAdd() {
  editingId.value = null
  form.value = {
    studentNo: '',
    name: '',
    gender: 0,
    phone: '',
    email: '',
    birthDate: null,
    address: '',
    remark: ''
  }
  dialogVisible.value = true
}

function handleEdit(row) {
  editingId.value = row.id
  form.value = { ...row }
  dialogVisible.value = true
}

async function handleDelete(row) {
  await ElMessageBox.confirm(`确定要删除学生 "${row.name}" 吗？`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
  await deleteStudent(row.id)
  ElMessage.success('删除成功')
  fetchData()
}

async function handleSubmit() {
  await formRef.value.validate()
  submitLoading.value = true
  try {
    // 将空字符串转换为 null，避免后端验证报错
    const data = {
      ...form.value,
      phone: form.value.phone || null,
      email: form.value.email || null,
      address: form.value.address || null,
      remark: form.value.remark || null
    }
    if (editingId.value) {
      await updateStudent(editingId.value, data)
      ElMessage.success('修改成功')
    } else {
      await createStudent(data)
      ElMessage.success('新增成功')
    }
    dialogVisible.value = false
    fetchData()
  } finally {
    submitLoading.value = false
  }
}

function resetForm() {
  formRef.value?.resetFields()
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

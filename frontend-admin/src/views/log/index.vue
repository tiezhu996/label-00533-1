<template>
  <div class="page-container">
    <!-- 搜索区域 -->
    <div class="search-form">
      <el-form :model="queryParams" @submit.prevent="handleSearch">
        <el-row :gutter="16">
          <el-col :xs="24" :sm="8" :md="6">
            <el-form-item label="用户名">
              <el-input v-model="queryParams.username" placeholder="操作用户" clearable />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="8" :md="6">
            <el-form-item label="模块">
              <el-select v-model="queryParams.module" placeholder="全部" clearable style="width: 100%">
                <el-option label="认证" value="认证" />
                <el-option label="学生管理" value="学生管理" />
                <el-option label="用户管理" value="用户管理" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="8" :md="6">
            <el-form-item label="操作类型">
              <el-select v-model="queryParams.action" placeholder="全部" clearable style="width: 100%">
                <el-option label="登录" value="登录" />
                <el-option label="注册" value="注册" />
                <el-option label="新增" value="新增" />
                <el-option label="修改" value="修改" />
                <el-option label="删除" value="删除" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="8" :md="6">
            <el-form-item label="状态">
              <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 100%">
                <el-option label="成功" :value="1" />
                <el-option label="失败" :value="0" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="12" :md="8">
            <el-form-item label="时间范围">
              <el-date-picker
                v-model="dateRange"
                type="daterange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="YYYY-MM-DD"
                style="width: 100%"
                @change="handleDateChange"
              />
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
      <!-- 桌面端表格 -->
      <el-table v-if="!isMobile" :data="tableData" v-loading="loading" stripe border>
        <el-table-column prop="username" label="操作用户" min-width="90" />
        <el-table-column prop="module" label="模块" min-width="80" />
        <el-table-column prop="action" label="操作类型" min-width="80" />
        <el-table-column prop="description" label="操作描述" min-width="120" show-overflow-tooltip />
        <el-table-column prop="requestUrl" label="请求URL" min-width="120" show-overflow-tooltip />
        <el-table-column prop="requestMethod" label="方法" width="70" />
        <el-table-column prop="ipAddress" label="IP地址" min-width="110" />
        <el-table-column prop="executionTime" label="耗时" width="70" />
        <el-table-column prop="status" label="状态" width="70">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'danger'" size="small">
              {{ row.statusText }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createdAt" label="操作时间" min-width="150">
          <template #default="{ row }">
            {{ formatDate(row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="70" fixed="right" align="center">
          <template #default="{ row }">
            <el-button type="primary" link size="small" @click="handleDetail(row)">详情</el-button>
          </template>
        </el-table-column>
      </el-table>

      <!-- 移动端卡片列表 -->
      <div v-else class="card-list" v-loading="loading">
        <div v-if="tableData.length === 0" class="empty-tip">暂无数据</div>
        <div v-for="item in tableData" :key="item.id" class="card-item">
          <div class="card-header">
            <span class="card-title">{{ item.username || '-' }}</span>
            <el-tag size="small" :type="item.status === 1 ? 'success' : 'danger'">
              {{ item.statusText }}
            </el-tag>
          </div>
          <div class="card-body">
            <div class="card-row">
              <span class="label">模块</span>
              <span class="value">{{ item.module }}</span>
            </div>
            <div class="card-row">
              <span class="label">操作类型</span>
              <span class="value">{{ item.action }}</span>
            </div>
            <div class="card-row">
              <span class="label">操作描述</span>
              <span class="value">{{ item.description }}</span>
            </div>
            <div class="card-row">
              <span class="label">操作时间</span>
              <span class="value">{{ formatDate(item.createdAt) }}</span>
            </div>
          </div>
          <div class="card-footer">
            <el-button type="primary" size="small" @click="handleDetail(item)">详情</el-button>
          </div>
        </div>
      </div>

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

    <!-- 详情对话框 -->
    <el-dialog v-model="detailDialogVisible" title="日志详情" :width="isMobile ? '95%' : '600px'" destroy-on-close>
      <div class="detail-content">
        <el-descriptions :column="isMobile ? 1 : 2" border>
          <el-descriptions-item label="操作用户">{{ currentLog.username || '-' }}</el-descriptions-item>
          <el-descriptions-item label="模块">{{ currentLog.module }}</el-descriptions-item>
          <el-descriptions-item label="操作类型">{{ currentLog.action }}</el-descriptions-item>
          <el-descriptions-item label="状态">
            <el-tag :type="currentLog.status === 1 ? 'success' : 'danger'">
              {{ currentLog.statusText }}
            </el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="请求URL" :span="isMobile ? 1 : 2">{{ currentLog.requestUrl }}</el-descriptions-item>
          <el-descriptions-item label="请求方法">{{ currentLog.requestMethod }}</el-descriptions-item>
          <el-descriptions-item label="IP地址">{{ currentLog.ipAddress }}</el-descriptions-item>
          <el-descriptions-item label="耗时">{{ currentLog.executionTime }} ms</el-descriptions-item>
          <el-descriptions-item label="操作时间">{{ formatDate(currentLog.createdAt) }}</el-descriptions-item>
          <el-descriptions-item label="操作描述" :span="isMobile ? 1 : 2">{{ currentLog.description }}</el-descriptions-item>
          <el-descriptions-item v-if="currentLog.errorMessage" label="错误信息" :span="isMobile ? 1 : 2">
            <span class="error-text">{{ currentLog.errorMessage }}</span>
          </el-descriptions-item>
        </el-descriptions>
      </div>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, onUnmounted } from 'vue'
import { getOperationLogList } from '@/api/log'

const loading = ref(false)
const tableData = ref([])
const total = ref(0)
const detailDialogVisible = ref(false)
const currentLog = ref({})
const dateRange = ref(null)
const isMobile = ref(false)

function checkMobile() {
  isMobile.value = window.innerWidth < 768
}

const queryParams = reactive({
  username: '',
  module: '',
  action: '',
  status: null,
  startTime: null,
  endTime: null,
  pageIndex: 1,
  pageSize: 10
})

function formatDate(dateStr) {
  if (!dateStr) return ''
  return new Date(dateStr).toLocaleString('zh-CN')
}

function handleDateChange(val) {
  if (val) {
    queryParams.startTime = val[0] + ' 00:00:00'
    queryParams.endTime = val[1] + ' 23:59:59'
  } else {
    queryParams.startTime = null
    queryParams.endTime = null
  }
}

async function fetchData() {
  loading.value = true
  try {
    const res = await getOperationLogList(queryParams)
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
  queryParams.username = ''
  queryParams.module = ''
  queryParams.action = ''
  queryParams.status = null
  queryParams.startTime = null
  queryParams.endTime = null
  dateRange.value = null
  queryParams.pageIndex = 1
  fetchData()
}

function handleDetail(row) {
  currentLog.value = row
  detailDialogVisible.value = true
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
.error-text {
  color: #f56c6c;
}

// 详情内容区域
.detail-content {
  max-height: 60vh;
  overflow-y: auto;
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
          flex-shrink: 0;
        }

        .value {
          color: #303133;
          font-size: 13px;
          text-align: right;
          word-break: break-all;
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

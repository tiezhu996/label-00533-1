/**
 * 统一表单验证规则
 */

// 手机号验证器
export const phoneValidator = (rule, value, callback) => {
  if (value && !/^1[3-9]\d{9}$/.test(value)) {
    callback(new Error('手机号格式不正确'))
  } else {
    callback()
  }
}

// 邮箱验证器
export const emailValidator = (rule, value, callback) => {
  if (value && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) {
    callback(new Error('邮箱格式不正确'))
  } else {
    callback()
  }
}

// 手机号验证规则
export const phoneRules = [
  { max: 20, message: '手机号长度不能超过20个字符', trigger: 'blur' },
  { validator: phoneValidator, trigger: 'blur' }
]

// 邮箱验证规则
export const emailRules = [
  { max: 100, message: '邮箱长度不能超过100个字符', trigger: 'blur' },
  { validator: emailValidator, trigger: 'blur' }
]

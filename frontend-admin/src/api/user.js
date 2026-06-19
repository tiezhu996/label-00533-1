import request from '@/utils/request'

export function getUserList(params) {
  return request.get('/user', { params })
}

export function getUserById(id) {
  return request.get(`/user/${id}`)
}

export function getCurrentUser() {
  return request.get('/user/current')
}

export function createUser(data) {
  return request.post('/user', data)
}

export function updateUser(id, data) {
  return request.put(`/user/${id}`, data)
}

export function deleteUser(id) {
  return request.delete(`/user/${id}`)
}

export function changePassword(data) {
  return request.put('/user/password', data)
}

export function resetPassword(id, newPassword = '123456') {
  return request.put(`/user/${id}/reset-password`, { newPassword })
}

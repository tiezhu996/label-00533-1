import request from '@/utils/request'

export function getStudentList(params) {
  return request.get('/student', { params })
}

export function getStudentById(id) {
  return request.get(`/student/${id}`)
}

export function createStudent(data) {
  return request.post('/student', data)
}

export function updateStudent(id, data) {
  return request.put(`/student/${id}`, data)
}

export function deleteStudent(id) {
  return request.delete(`/student/${id}`)
}

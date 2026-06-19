using System.Text.Json;
using StudentManagement.Models;

namespace StudentManagement.Data;

/// <summary>
/// 二进制文件数据存储
/// </summary>
public class BinaryDataStore
{
    private readonly string _dataDirectory;
    private readonly string _usersFile;
    private readonly string _studentsFile;
    private readonly string _logsFile;
    private readonly object _lockObj = new();

    private List<SysUser> _users = new();
    private List<Student> _students = new();
    private List<SysOperationLog> _logs = new();

    private long _userIdCounter = 0;
    private long _studentIdCounter = 0;
    private long _logIdCounter = 0;

    public BinaryDataStore(IConfiguration configuration)
    {
        _dataDirectory = configuration["DataStore:Directory"] ?? "Data/Store";
        
        // 确保目录存在
        if (!Directory.Exists(_dataDirectory))
        {
            Directory.CreateDirectory(_dataDirectory);
        }

        _usersFile = Path.Combine(_dataDirectory, "users.dat");
        _studentsFile = Path.Combine(_dataDirectory, "students.dat");
        _logsFile = Path.Combine(_dataDirectory, "logs.dat");

        LoadAllData();
    }

    #region 数据加载和保存

    private void LoadAllData()
    {
        lock (_lockObj)
        {
            _users = LoadFromFile<List<SysUser>>(_usersFile) ?? new List<SysUser>();
            _students = LoadFromFile<List<Student>>(_studentsFile) ?? new List<Student>();
            _logs = LoadFromFile<List<SysOperationLog>>(_logsFile) ?? new List<SysOperationLog>();

            _userIdCounter = _users.Count > 0 ? _users.Max(u => u.Id) : 0;
            _studentIdCounter = _students.Count > 0 ? _students.Max(s => s.Id) : 0;
            _logIdCounter = _logs.Count > 0 ? _logs.Max(l => l.Id) : 0;
        }
    }

    private T? LoadFromFile<T>(string filePath) where T : class
    {
        if (!File.Exists(filePath)) return null;

        try
        {
            var bytes = File.ReadAllBytes(filePath);
            var json = System.Text.Encoding.UTF8.GetString(bytes);
            return JsonSerializer.Deserialize<T>(json);
        }
        catch
        {
            return null;
        }
    }

    private void SaveToFile<T>(string filePath, T data)
    {
        var json = JsonSerializer.Serialize(data);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        File.WriteAllBytes(filePath, bytes);
    }

    private void SaveUsers()
    {
        SaveToFile(_usersFile, _users);
    }

    private void SaveStudents()
    {
        SaveToFile(_studentsFile, _students);
    }

    private void SaveLogs()
    {
        SaveToFile(_logsFile, _logs);
    }

    #endregion

    #region 用户操作

    public List<SysUser> GetAllUsers()
    {
        lock (_lockObj)
        {
            return _users.ToList();
        }
    }

    public SysUser? GetUserById(long id)
    {
        lock (_lockObj)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }
    }

    public SysUser? GetUserByUsername(string username)
    {
        lock (_lockObj)
        {
            return _users.FirstOrDefault(u => u.Username == username);
        }
    }

    public SysUser AddUser(SysUser user)
    {
        lock (_lockObj)
        {
            user.Id = ++_userIdCounter;
            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;
            _users.Add(user);
            SaveUsers();
            return user;
        }
    }

    public SysUser? UpdateUser(SysUser user)
    {
        lock (_lockObj)
        {
            var existing = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existing == null) return null;

            existing.Nickname = user.Nickname;
            existing.Email = user.Email;
            existing.Phone = user.Phone;
            existing.Avatar = user.Avatar;
            existing.Role = user.Role;
            existing.Status = user.Status;
            existing.UpdatedAt = DateTime.Now;
            
            SaveUsers();
            return existing;
        }
    }

    public bool DeleteUser(long id)
    {
        lock (_lockObj)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;

            _users.Remove(user);
            SaveUsers();
            return true;
        }
    }

    public bool UpdateUserPassword(long id, string newPassword)
    {
        lock (_lockObj)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;

            user.Password = newPassword;
            user.UpdatedAt = DateTime.Now;
            SaveUsers();
            return true;
        }
    }

    #endregion

    #region 学生操作

    public List<Student> GetAllStudents()
    {
        lock (_lockObj)
        {
            return _students.ToList();
        }
    }

    public Student? GetStudentById(long id)
    {
        lock (_lockObj)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }
    }

    public Student? GetStudentByStudentNo(string studentNo)
    {
        lock (_lockObj)
        {
            return _students.FirstOrDefault(s => s.StudentNo == studentNo);
        }
    }

    public Student AddStudent(Student student)
    {
        lock (_lockObj)
        {
            student.Id = ++_studentIdCounter;
            student.CreatedAt = DateTime.Now;
            student.UpdatedAt = DateTime.Now;
            _students.Add(student);
            SaveStudents();
            return student;
        }
    }

    public Student? UpdateStudent(Student student)
    {
        lock (_lockObj)
        {
            var existing = _students.FirstOrDefault(s => s.Id == student.Id);
            if (existing == null) return null;

            existing.StudentNo = student.StudentNo;
            existing.Name = student.Name;
            existing.Phone = student.Phone;
            existing.Email = student.Email;
            existing.Gender = student.Gender;
            existing.BirthDate = student.BirthDate;
            existing.Address = student.Address;
            existing.Remark = student.Remark;
            existing.Status = student.Status;
            existing.UpdatedAt = DateTime.Now;

            SaveStudents();
            return existing;
        }
    }

    public bool DeleteStudent(long id)
    {
        lock (_lockObj)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return false;

            _students.Remove(student);
            SaveStudents();
            return true;
        }
    }

    #endregion

    #region 操作日志

    public List<SysOperationLog> GetAllLogs()
    {
        lock (_lockObj)
        {
            return _logs.ToList();
        }
    }

    public SysOperationLog? GetLogById(long id)
    {
        lock (_lockObj)
        {
            return _logs.FirstOrDefault(l => l.Id == id);
        }
    }

    public SysOperationLog AddLog(SysOperationLog log)
    {
        lock (_lockObj)
        {
            log.Id = ++_logIdCounter;
            log.CreatedAt = DateTime.Now;
            _logs.Add(log);
            SaveLogs();
            return log;
        }
    }

    #endregion

    #region 初始化

    public void InitializeDefaultData()
    {
        lock (_lockObj)
        {
            // 如果没有用户，创建默认管理员
            if (_users.Count == 0)
            {
                var admin = new SysUser
                {
                    Id = ++_userIdCounter,
                    Username = "admin",
                    Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Nickname = "系统管理员",
                    Role = 1,
                    Status = 1,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _users.Add(admin);
                SaveUsers();
            }
        }
    }

    #endregion
}

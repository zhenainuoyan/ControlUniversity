using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace ControlUniversity
{
    public class ChatHub : Hub
    {
        // 记录 ConnectionId -> 用户名（教师固定为 "Teacher"，学生为学号/姓名）
        private static readonly Dictionary<string, string> userMap = new Dictionary<string, string>();
        private static readonly object locker = new object();

        // 通知在线的教师端刷新学生列表
        private void NotifyTeacherStudentList()
        {
            string teacherConn;
            List<object> students;

            lock (locker)
            {
                teacherConn = userMap.FirstOrDefault(x => x.Value == "Teacher").Key;
                students = userMap.Where(x => x.Value != "Teacher")
                                  .Select(x => (object)new { connId = x.Key, name = x.Value })
                                  .ToList();
            }

            if (!string.IsNullOrEmpty(teacherConn))
            {
                Clients.Client(teacherConn).updateStudentList(students);
            }
        }

        // 有人建立连接
        public override Task OnConnected()
        {
            string name = Context.QueryString["username"];
            if (!string.IsNullOrWhiteSpace(name))
            {
                lock (locker)
                {
                    userMap[Context.ConnectionId] = name;
                }

                // 关键：无论是教师还是学生连入，都调用 NotifyTeacherStudentList()
                // - 教师连入时：立即推送当前所有在线学生名单给教师
                //   （确保即使学生先登录、教师后登录，教师一上线也能立刻看到学生名单）
                // - 学生连入时：通知在线的教师刷新学生列表（有新学生上线）
                NotifyTeacherStudentList();
            }
            return base.OnConnected();
        }

        // 有人断开连接
        public override Task OnDisconnected(bool stopCalled)
        {
            lock (locker)
            {
                if (userMap.ContainsKey(Context.ConnectionId))
                {
                    userMap.Remove(Context.ConnectionId);
                }
            }
            NotifyTeacherStudentList();
            return base.OnDisconnected(stopCalled);
        }

        // 学生发消息给教师
        public void SendToTeacher(string fromName, string message)
        {
            string teacherConn;
            lock (locker)
            {
                teacherConn = userMap.FirstOrDefault(x => x.Value == "Teacher").Key;
            }

            if (!string.IsNullOrEmpty(teacherConn))
            {
                Clients.Client(teacherConn).receiveMessage(fromName, message);
            }
        }

        // 教师私聊某个学生
        public void SendPrivateToStudent(string connId, string message)
        {
            Clients.Client(connId).receiveMessage("教师(私聊)", message);
        }

        // 教师群发给所有在线学生
        public void BroadcastToAllStudents(string message)
        {
            List<string> allStudents;
            lock (locker)
            {
                allStudents = userMap.Where(x => x.Value != "Teacher")
                                     .Select(x => x.Key)
                                     .ToList();
            }

            if (allStudents.Count > 0)
            {
                Clients.Clients(allStudents).receiveMessage("教师(群发)", message);
            }
        }
    }
}
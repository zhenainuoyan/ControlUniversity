(function () {
    function initChat() {
        var cfg = window.ChatConfig;
        if (!cfg || !cfg.role) return;

        var chat = $.connection.chatHub;
        if (!chat) return;

        chat.client.receiveMessage = function (from, message) {
            var item = $('<div></div>')
                .append($('<b></b>').text(from + ': '))
                .append(document.createTextNode(message));
            $('#chatBox').append(item);
            var box = document.getElementById('chatBox');
            if (box) box.scrollTop = box.scrollHeight;
        };

        if (cfg.role === '教务教师') {
            chat.client.updateStudentList = function (students) {
                $('#studentList').empty();
                $('#studentCount').text(students.length);
                students.forEach(function (s) {
                    var li = $('<li style="padding:3px 6px; cursor:pointer; color:#409eff;"></li>')
                        .attr('data-id', s.connId)
                        .text('● ' + s.name + ' (点击私聊)');
                    $('#studentList').append(li);
                });
            };

            $.connection.hub.qs = { 'username': 'Teacher' };
            $.connection.hub.start().done(function () {
                $('#broadcastBtn').off('click').on('click', function () {
                    var msg = $('#broadcastMsg').val();
                    if (msg && msg.trim()) {
                        chat.server.broadcastToAllStudents(msg);
                        var item = $('<div style="color:#409eff;"></div>')
                            .append($('<b></b>').text('我(群发): '))
                            .append(document.createTextNode(msg));
                        $('#chatBox').append(item);
                        $('#broadcastMsg').val('');
                        var box = document.getElementById('chatBox');
                        if (box) box.scrollTop = box.scrollHeight;
                    }
                });

                $('#studentList').off('click', 'li').on('click', 'li', function () {
                    var connId = $(this).attr('data-id');
                    var stuName = $(this).text();
                    var msg = prompt('发送私聊消息给 ' + stuName + '：');
                    if (msg && msg.trim()) {
                        chat.server.sendPrivateToStudent(connId, msg);
                        var item = $('<div style="color:#67c23a;"></div>')
                            .append($('<b></b>').text('我(私聊): '))
                            .append(document.createTextNode(msg));
                        $('#chatBox').append(item);
                        var box = document.getElementById('chatBox');
                        if (box) box.scrollTop = box.scrollHeight;
                    }
                });
            });
        } else if (cfg.role === '注册学员') {
            $.connection.hub.qs = { 'username': cfg.userName || '' };
            $.connection.hub.start().done(function () {
                $('#sendBtn').off('click').on('click', function () {
                    var msg = $('#msgInput').val();
                    if (msg && msg.trim()) {
                        chat.server.sendToTeacher(cfg.userName, msg);
                        var item = $('<div></div>')
                            .append($('<b></b>').text('我: '))
                            .append(document.createTextNode(msg));
                        $('#chatBox').append(item);
                        $('#msgInput').val('');
                        var box = document.getElementById('chatBox');
                        if (box) box.scrollTop = box.scrollHeight;
                    }
                });
            });
        }
    }

    if (window.$) {
        $(initChat);
    } else {
        window.addEventListener('DOMContentLoaded', initChat);
    }
})();
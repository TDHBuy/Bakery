using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HPCakes.pattern
{
    public class CommandManager
    {
        private Stack<ICommand> _undoStack = new Stack<ICommand>();  // Lưu các lệnh đã thực hiện
        private Stack<ICommand> _redoStack = new Stack<ICommand>();  // Lưu các lệnh đã Undo

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear();  // Khi có thao tác mới, xóa toàn bộ redo stack
        }

        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                ICommand command = _undoStack.Pop();
                command.Undo();
                _redoStack.Push(command); // Đẩy lệnh vào stack redo
            }
            else
            {
                throw new System.Exception("Không có thao tác nào để hoàn tác.");
            }
        }

        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                ICommand command = _redoStack.Pop();
                command.Redo();
                _undoStack.Push(command); // Đẩy lệnh lại vào stack undo sau khi thực thi lại
            }
            else
            {
                throw new System.Exception("Không có thao tác nào để thực hiện lại.");
            }
        }

        public bool CanUndo() => _undoStack.Count > 0;
        public bool CanRedo() => _redoStack.Count > 0;
    }

}

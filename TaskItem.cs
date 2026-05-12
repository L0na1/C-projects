using System;
using System.Collections.Generic;
using System.Text;

namespace Todo
{
    public class TaskItem
    {
        
        
            int id;
            public int Id { get { return id; } set { value = id; } }
            string text;
            public string Text { get { return text; } set { value = text; } }
            bool isDone;
            public bool IsDone { get { return isDone; } set { value = isDone; } }

            public TaskItem(int id, string text)
            {
                Id = id;
                Text = text;
                IsDone = false;
            }
        

    }
}

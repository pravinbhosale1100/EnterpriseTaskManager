using FlowTrack.Domain.Entities.Common;
using FlowTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowTrack.Domain.Entities;

    public class ToDoTask : Entity
    {
        public string Title { get; private set; }
        public string Description { get; private set; } = string.Empty;
        public Guid ProjectId { get; private set; }
        public Guid? AssignedUserId { get; private set; }       
        public TaskPriority Priority { get; private set; }
        public ToDoTaskStatus Status { get; private set; }
        public DateTime DueDate { get; private set; }

        public ToDoTask(string title,string? description,Guid projectId, Guid? assignedUserId,DateTime dueDate,TaskPriority priority)
        {
            if(string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be null or empty.", nameof(title));
            }
            if(projectId == Guid.Empty)
            {
                throw new ArgumentException("ProjectId cannot be empty.", nameof(projectId));
            }
            if(dueDate <= DateTime.UtcNow)
            {
                throw new ArgumentException("Due date cannot be in the past.", nameof(dueDate));
            }
            Title = title.Trim();
            Description = description?.Trim() ?? string.Empty;
            ProjectId = projectId;
            AssignedUserId = assignedUserId;
            Priority = priority;
            Status = ToDoTaskStatus.Draft;
            DueDate = dueDate;
        }

        public void Assign(Guid assignedUserId)
        { 
          if(assignedUserId == Guid.Empty)
            {
                throw new ArgumentException("AssignedUserId cannot be empty", nameof(assignedUserId));
            }

          if(assignedUserId == AssignedUserId)
          {
            throw new ArgumentException("Cannot Assign for Same User", nameof(assignedUserId));
          }

          if(Status == ToDoTaskStatus.Archived)
            {
                throw new InvalidOperationException("Task is archived.");
            }

            if (Status == ToDoTaskStatus.Completed)
            {
                throw new InvalidOperationException("Task is already completed.");
            }
            AssignedUserId = assignedUserId;
            Status = ToDoTaskStatus.Assigned;
            MarkAsUpdated();
        }
        public void Accept()
    {

    }
    }


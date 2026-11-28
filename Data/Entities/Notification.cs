using System;
using System.Collections.Generic;

namespace SocialMediaApplicationAPI.Data.Entities;

public partial class Notification
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid CreatorId { get; set; }

    public string TypeId { get; set; } = null!;

    public bool Read { get; set; }

    public Guid? PostId { get; set; }

    public Guid? CommentId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Comment? Comment { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual Post? Post { get; set; }

    public virtual NotificationType Type { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}

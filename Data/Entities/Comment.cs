using System;
using System.Collections.Generic;

namespace SocialMediaApplicationAPI.Data.Entities;

public partial class Comment
{
    public Guid Id { get; set; }

    public string Content { get; set; } = null!;

    public Guid AuthorId { get; set; }

    public Guid PostId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User Author { get; set; } = null!;

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual Post Post { get; set; } = null!;
}

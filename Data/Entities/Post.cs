using System;
using System.Collections.Generic;

namespace SocialMediaApplicationAPI.Data.Entities;

public partial class Post
{
    public Guid Id { get; set; }

    public Guid AuthorId { get; set; }

    public string? Content { get; set; }

    public string? Image { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User Author { get; set; } = null!;

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}

using System;
using System.Collections.Generic;

namespace SocialMediaApplicationAPI.Data.Entities;

public partial class NotificationType
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}

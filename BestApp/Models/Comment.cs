using System;
using System.Collections.Generic;

namespace BestApp.Models;

public partial class Comment
{
    public int CommentId { get; set; }

    public string Message { get; set; } = null!;

    public int MasterId { get; set; }

    public int RequestId { get; set; }

}

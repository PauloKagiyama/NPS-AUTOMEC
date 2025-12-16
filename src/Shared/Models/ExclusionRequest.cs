using System;
using System.Collections.Generic;

namespace NpsExclusionApp.Shared.Models
{
    public enum RequestStatus
    {
        Pending,
        UnderReview,
        Approved,
        Rejected,
        Deleted
    }

    public class ExclusionRequest
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string RequesterId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }

    public class Attachment
    {
        public Guid Id { get; set; }
        public Guid ExclusionRequestId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string BlobPath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long Size { get; set; }
        public string UploadedById { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }

    public class Comment
    {
        public Guid Id { get; set; }
        public Guid ExclusionRequestId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class Vote
    {
        public Guid Id { get; set; }
        public Guid ExclusionRequestId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public bool Approve { get; set; }
        public string? Comment { get; set; }
        public DateTime VotedAt { get; set; }
    }
}

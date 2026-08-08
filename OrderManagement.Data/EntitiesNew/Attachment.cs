using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Index("TransactionId", Name = "Attachments_TransactionId")]
public partial class Attachment
{
    [Key]
    public int AttachmentId { get; set; }

    public int Type { get; set; }

    public long TransactionId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string FileName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ContentType { get; set; } = null!;

    public byte[] FileData { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreatedDateUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ChangedDateUtc { get; set; }
}

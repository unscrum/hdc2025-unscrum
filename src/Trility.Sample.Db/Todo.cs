using System;

namespace Trility.Sample.Db;

public abstract class GuidId
{
    public abstract Guid Id { get; set; }
}
public class Todo:GuidId
{
    public override Guid Id { get; set; }
    public string Title { get; set; }
    
    public DateTime? Completed { get; set; }
}
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Trility.Sample.Models;

[JsonSerializable(typeof(List<Message>))]
public partial class MessageContext : JsonSerializerContext
{
}
using System;

namespace Trility.Sample.Services;

[Serializable]
public class ChatIntegrationException(string msg) : Exception(msg);
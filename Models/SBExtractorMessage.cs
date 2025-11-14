using Newtonsoft.Json;

namespace ServiceBusMessagePoster.Models;

/// <summary>
/// Represents a message from the Service Bus for the client "Viscofan".
/// </summary>
public class SBExtractorMessage
{
    /// <summary>
    /// Gets the client identifier for the message. For example, "Viscofan".
    /// </summary>
    public string ClientId => "Viscofan";

    /// <summary>
    /// Gets or sets the message details.
    /// </summary>
    [JsonProperty("Message")]
    public ExtractorMessageDetails Message { get; set; }
}

/// <summary>
/// Represents the details of a message from the Service Bus.
/// </summary>
public class ExtractorMessageDetails
{
    /// <summary>
    /// Gets or sets the list of attachment URLs associated with the message.
    /// </summary>
    [JsonProperty("attachmentUrls")]
    public List<string> AttachmentUrls { get; set; }

    /// <summary>
    /// Gets or sets the correlation ID for tracking the message.
    /// </summary>
    [JsonProperty("correlationId")]
    public string CorrelationId { get; set; }
}

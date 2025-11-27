using PeanutButter.EasyArgs.Attributes;

namespace elasticsearch_index_create_serverless_fail;

public interface IOptions
{
    [Required]
    [Description("The url to the SERVERLESS Elasticsearch instance")]
    string Url { get; set; }
    [Description("The api key to authenticate against the SERVERLESS Elasticsearch instance")]
    [Required]
    string ApiKey { get; set; }
}
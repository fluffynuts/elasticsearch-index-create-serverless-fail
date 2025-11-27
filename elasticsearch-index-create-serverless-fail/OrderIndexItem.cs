using System;
using System.Text.Json.Serialization;

namespace elasticsearch_index_create_serverless_fail;

public class OrderIndexItem
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("order_id")]
    public int OrderId { get; set; }

    [JsonPropertyName("date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("store_id")]
    public int StoreId { get; set; }

    [JsonPropertyName("call_center_id")]
    public int CallCenterId { get; set; }

    [JsonPropertyName("first_name")]
    [PersonalIdentifier]
    public string FirstName { get; set; }

    [JsonPropertyName("last_name")]
    [PersonalIdentifier]
    public string LastName { get; set; }

    [JsonPropertyName("group_id")]
    public int GroupId { get; set; }

    [JsonPropertyName("brand_id")]
    public int BrandId { get; set; }

    [JsonPropertyName("source")]
    public string Source { get; set; }

    [JsonPropertyName("customer_id")]
    public int CustomerId { get; set; }
}

public class PersonalIdentifierAttribute : Attribute;
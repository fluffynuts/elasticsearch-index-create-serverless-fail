using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using elasticsearch_index_create_serverless_fail;
using PeanutButter.EasyArgs;
using PeanutButter.Utils;


var options = args.ParseTo<IOptions>();
var client = CreateClient(options);
var now = DateTime.Now;
var indexName = $"test-{now.Year:0000}{now.Month:00}{now.Day:00}{now.Hour:00}{now.Minute:00}{now.Second:00}";
var createIndexResponse = client.Indices.Create<OrderIndexItem>(index =>
    index.Index(indexName)
        .Mappings(m =>
            m.Source(s =>
                    s.Includes(
                        GenerateIncludedPropertyNames()
                    )
                )
                .Properties(p =>
                    p.Keyword(o => o.Id)
                ).Properties(p =>
                    p.IntegerNumber(o => o.OrderId)
                ).Properties(p =>
                    p.IntegerNumber(o => o.CallCenterId)
                ).Properties(p =>
                    p.IntegerNumber(o => o.StoreId)
                ).Properties(p =>
                    p.IntegerNumber(o => o.GroupId)
                ).Properties(p =>
                    p.IntegerNumber(o => o.CustomerId)
                ).Properties(p =>
                    p.Keyword(s => s.FirstName)
                ).Properties(p =>
                    p.Keyword(o => o.LastName)
                ).Properties(p =>
                    p.Date(o => o.Date)
                )
        )
);

if (createIndexResponse.IsSuccess())
{
    Console.WriteLine($"Index created: {indexName}");
}
else
{
    Console.WriteLine(
        $"""
         Index creation fails, response follows:
         {createIndexResponse.Stringify()}
         """
    );
}


ElasticsearchClient CreateClient(
    IOptions opts
)
{
    var connectionSettings = new ElasticsearchClientSettings(
        new Uri(opts.Url)
    ).Authentication(new Base64ApiKey(opts.ApiKey));
    return new ElasticsearchClient(connectionSettings);
}

string[] GenerateIncludedPropertyNames()
{
    var props = typeof(OrderIndexItem)
        .GetProperties(BindingFlags.Public | BindingFlags.Instance);
    var result = new List<string>();
    foreach (var prop in props)
    {
        var attributes = prop.GetCustomAttributes().ToArray();
        if (attributes.Any(a => a is PersonalIdentifierAttribute))
        {
            continue;
        }

        var nameAttribute = attributes.OfType<JsonPropertyNameAttribute>()
            .FirstOrDefault();
        if (nameAttribute is null)
        {
            continue;
        }

        result.Add(nameAttribute.Name);
    }

    return result.ToArray();
}
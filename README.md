Elasticsearch index create fails at serverless instances
---

To run the reproduction, either run the included `run-demo` script,
which will prompt for an url and api key, or run the demo directly
with:
```
dotnet run --project elasticsearch-index-create-serverless-fail/elasticsearch-index-create-serverless-fail.csproj -- \
  --url <serverless url> --api-key <api key>
```

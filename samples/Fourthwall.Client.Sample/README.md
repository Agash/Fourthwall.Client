# Fourthwall.Client.Sample

Receives Fourthwall webhooks and prints them.

```bash
cd samples/Fourthwall.Client.Sample
dotnet user-secrets set "Fourthwall:SigningSecret" "<value>"
dotnet run --urls http://localhost:5202
```

Fourthwall needs a public address. A tunnel gives one, for example with [dev tunnels](https://aka.ms/devtunnels/docs):

```bash
devtunnel host -p 5202 --allow-anonymous
```

In the Fourthwall dashboard, create a webhook for `https://<tunnel>/webhooks/fourthwall` under Settings, For developers. The signing secret is shown
there.

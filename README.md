# Dloizides.ContactForm

Public contact and meeting-request form endpoint for FastEndpoints apps.

## Use

```csharp
builder.Services.AddSmtpEmail(o => builder.Configuration.GetSection("Smtp").Bind(o));
builder.Services.AddContactForm(builder.Configuration);
builder.Services.AddFastEndpoints(o => o.Assemblies = [ContactFormEndpoints.Assembly]);
```

The host must also register the `PublicWrite` rate-limit policy (`RateLimiting.Defaults`) and an `IEmailService`.

## Behaviour

- `POST /contact` (under the host's route prefix), anonymous, `PublicWrite` rate limit.
- `website` set: honeypot, returns 200 `{"ok":true}` and sends nothing.
- `siteId` set: meeting request to that site's profile; unknown site returns 400.
- Otherwise: contact email to `ContactForm:Recipient`.
- Delivery failure returns 502.

## Configuration

```json
"ContactForm": {
  "Recipient": "hello@example.com",
  "Sites": {
    "mysite": { "Recipient": "sales@example.com", "SubjectTag": "My site", "SourceLine": "Sent from the website form." }
  }
}
```

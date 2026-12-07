# Changelog

## 1.1.1

- `Confirmation.FromAddress` documented as optional: unset, the confirmation is sent from the host `Smtp:FromAddress`, so each relay keeps its own allowed sender.

## 1.1.0

- Per-site `Confirmation`: after the site notify email succeeds, one thank-you email goes to the visitor. Site copy only (subject, greeting, body); the only visitor text is a plain first name (letters, `-`, `'`, at most 30 characters), otherwise `FallbackGreeting`. Reply-To is the site recipient. A failed confirmation is logged and the visitor still gets 200. Startup fails when an enabled confirmation lacks Subject, FallbackGreeting or Body.

## 1.0.1

- First release: `POST /contact` endpoint extracted from NotificationService, `AddContactForm(configuration)`, `ContactFormEndpoints.Assembly`.

# Cirreum.Communications.Sms 2.0.0-preview.1 — the SMS contracts on .NET 11

The first preview of Cirreum.Communications.Sms 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 1.x, which continues to be serviced.

**`SmsOptions.ScheduledSendTime` is a `DateTimeOffset?`.** A scheduled time now carries its offset, so a local
time cannot be mistaken for UTC.

**The `ISmsService` documentation matches how it works.** A message that the provider refuses is an unsuccessful
result and is not thrown, `serviceId` is used when both senders are given, and validate-only does not contact the
provider.

## Compatibility

Breaking: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface may still change
before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.

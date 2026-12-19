# Cirreum.Communications.Sms Changelog

All notable changes to **Cirreum.Communications.Sms** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Releases up to and including 1.0.109 predate this file and are not recorded here.

---

## [Unreleased]

### Breaking

- Targets `net11.0` only. `net10.0` applications stay on 1.x. See [MIGRATION-v2.md](MIGRATION-v2.md).
- `SmsOptions.ScheduledSendTime` is a `DateTimeOffset?`. It was a `DateTime?`, which did not say which time
  zone it was in.

### Changed

- The `ISmsService` documentation now says that a message the provider refuses is returned as an unsuccessful
  result, that `serviceId` is used when both senders are given, that the configured sender is used only when
  neither is, and that validate-only does not contact the provider.

### Fixed

- The README no longer shows a registration method that does not exist, and its webhook example is form-encoded.

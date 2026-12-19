# Cirreum.Communications.Sms v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11. It also makes the scheduled time of a message unambiguous: a
`DateTime` did not say which time zone it was in, so a local time could be sent as if it were UTC.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |
| `DateTime? SmsOptions.ScheduledSendTime` | `DateTimeOffset? SmsOptions.ScheduledSendTime` |

## New Capabilities

None.

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Build.** Code that assigns a `DateTime` to `ScheduledSendTime` still compiles. Code that reads it as a
   `DateTime` does not; use `.Value.UtcDateTime`.
3. **Check where the value comes from.** A `DateTime` whose kind is `Utc` keeps its moment. One whose kind is
   `Local` or `Unspecified` is taken as the local time of the machine, so a UTC time that lost its kind, for
   example when read from a database, needs `DateTime.SpecifyKind(value, DateTimeKind.Utc)`.
4. **If you implement `ISmsService`,** compare it with the updated documentation: failures are results, and
   cancellation is thrown.

## What Didn't Change

- The `ISmsService` signatures, `MessageResult` and `MessageResponse`.
- The other `SmsOptions` members.

## Downstream Package Impact

`Cirreum.Communications.Sms.Twilio` moves to `net11.0` with its own major. It reads `ScheduledSendTime`, so it
needs a small change to build.

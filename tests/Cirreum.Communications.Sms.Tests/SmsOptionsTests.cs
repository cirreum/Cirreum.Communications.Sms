namespace Cirreum.Communications.Sms.Tests;

public sealed class SmsOptionsTests {

	[Theory]
	[InlineData(DateTimeKind.Utc)]
	[InlineData(DateTimeKind.Local)]
	[InlineData(DateTimeKind.Unspecified)]
	public void ScheduledSendTime_AssignedFromADateTime_KeepsTheMoment(DateTimeKind kind) {
		var time = new DateTime(2027, 1, 15, 9, 30, 0, kind);

		var options = new SmsOptions { ScheduledSendTime = time };

		options.ScheduledSendTime.Value.UtcDateTime.Should().Be(time.ToUniversalTime());
	}

	[Fact]
	public void ScheduledSendTime_KeepsItsOffset() {
		var time = new DateTimeOffset(2027, 1, 15, 9, 30, 0, TimeSpan.FromHours(-7));

		var options = new SmsOptions { ScheduledSendTime = time };

		options.ScheduledSendTime.Value.UtcDateTime.Should().Be(new DateTime(2027, 1, 15, 16, 30, 0, DateTimeKind.Utc));
	}

}

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Domain.Models.Moodle;
using HuflitNexus.Desktop.Infrastructure.Networking;
using Moq;
using Moq.Protected;
using Xunit;

namespace HuflitNexus.Tests.Infrastructure.Networking
{
    /// <summary>
    /// Unit tests for the Moodle API HTTP Client wrapper, utilizing mocked HTTP handlers.
    /// </summary>
    public class MoodleRepositoryTests
    {
        [Fact]
        public async Task GetEnrolledCoursesAsync_ValidResponse_DeserializesCorrectly()
        {
            // Arrange
            Console.WriteLine("[APP LOG] MODULE: MoodleRepositoryTests | ACTION: Initializing Mock HTTP Client | STATUS: EXECUTING");
            
            string dummyToken = "mock_wstoken_123";
            string mockJsonResponse = @"
            {
                ""nextoffset"": 0,
                ""courses"": [
                    {
                        ""id"": 105,
                        ""fullname"": ""Introduction to Artificial Intelligence"",
                        ""shortname"": ""CS_AI_101"",
                        ""startdate"": 1693526400,
                        ""visible"": true,
                        ""progress"": 85.5
                    }
                ]
            }";

            // We mock the protected SendAsync method of the HttpMessageHandler to intercept the network call
            Mock<HttpMessageHandler> handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage()
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(mockJsonResponse),
                })
                .Verifiable();

            HttpClient httpClient = new HttpClient(handlerMock.Object);
            MoodleRepository repository = new MoodleRepository(httpClient);

            // Act
            Console.WriteLine("[APP LOG] MODULE: MoodleRepositoryTests | ACTION: Executing API Call | STATUS: EXECUTING");
            TimelineClassificationResponse? response = await repository.GetEnrolledCoursesAsync(dummyToken);

            // Assert
            Console.WriteLine("[APP LOG] MODULE: MoodleRepositoryTests | ACTION: Validating Data Models | STATUS: EXECUTING");
            Assert.NotNull(response);
            Assert.NotNull(response.Courses);
            Assert.Single(response.Courses); // We expect exactly 1 course in our mock JSON

            MoodleCourse course = response.Courses.First();
            Assert.Equal(105, course.Id);
            Assert.Equal("Introduction to Artificial Intelligence", course.FullName);
            Assert.Equal("CS_AI_101", course.ShortName);
            Assert.True(course.Visible);
            Assert.Equal(85.5, course.Progress);
            
            Console.WriteLine("[APP LOG] MODULE: MoodleRepositoryTests | ACTION: Data Model Validation | STATUS: SUCCESS");
        }

        [Fact]
        public async Task GetEnrolledCoursesAsync_MoodleException_ReturnsNull()
        {
            // Arrange
            Console.WriteLine("[APP LOG] MODULE: MoodleRepositoryTests | ACTION: Initializing Exception Test | STATUS: EXECUTING");
            
            string dummyToken = "invalid_token";
            // Moodle returns HTTP 200 OK even for errors, but embeds an "exception" field in the JSON
            string errorJsonResponse = @"{""exception"": ""moodle_exception"", ""errorcode"": ""invalidtoken"", ""message"": ""Invalid token""}";

            Mock<HttpMessageHandler> handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage()
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(errorJsonResponse),
                })
                .Verifiable();

            HttpClient httpClient = new HttpClient(handlerMock.Object);
            MoodleRepository repository = new MoodleRepository(httpClient);

            // Act
            TimelineClassificationResponse? response = await repository.GetEnrolledCoursesAsync(dummyToken);

            // Assert
            Assert.Null(response);
            Console.WriteLine("[APP LOG] MODULE: MoodleRepositoryTests | ACTION: Exception Handling Validation | STATUS: SUCCESS");
        }
    }
}
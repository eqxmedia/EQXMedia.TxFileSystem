using System;
using System.IO;
using System.IO.Abstractions.TestingHelpers;
using System.Transactions;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    public sealed class CreateTextOperationTests
    {
        [Fact]
        public void CreateTextOperation_ReturnsStreamWriter()
        {
            var fileName = "/tmp/generatedfile.txt";

            var mockFileSystem = new MockFileSystem();

            StreamWriter streamWriter = null;

            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.CreateDirectory("/tmp");

                streamWriter = txFileSystem.File.CreateText(fileName);

                transactionScope.Complete();
            }

            Assert.IsAssignableFrom<StreamWriter>(streamWriter);
        }

        [Fact]
        public void CreateTextOperation_File_Exists()
        {
            var fileName = "/tmp/generatedfile.txt";

            var mockFileSystem = new MockFileSystem();
            TxFileSystem txFileSystem = null;

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.CreateDirectory("/tmp");

                txFileSystem.File.CreateText(fileName);

                transactionScope.Complete();
            }

            Assert.True(txFileSystem.File.Exists(fileName));
        }

        [Fact]
        public void CreateTextOperation_File_ContainsText()
        {
            var fileName = "/tmp/generatedfile.txt";

            var mockFileSystem = new MockFileSystem();

            TxFileSystem txFileSystem = null;

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.CreateDirectory("/tmp");

                var streamWriter = txFileSystem.File.CreateText(fileName);
                streamWriter.Write(GetLoremIpsumText());
                streamWriter.Flush();
                streamWriter.Close();

                transactionScope.Complete();
            }

            Assert.Equal(GetLoremIpsumText(), txFileSystem.File.ReadAllText(fileName));
        }

        [Fact]
        public void CreateTextOperation_ExceptionThrown_NoFileCreated()
        {
            var fileName = "/tmp/generatedfile.txt";

            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");

            Assert.ThrowsAsync<Exception>(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);

                    var streamWriter = txFileSystem.File.CreateText(fileName);
                    streamWriter.Write(GetLoremIpsumText());
                    streamWriter.Flush();
                    streamWriter.Close();

                    throw new Exception("Error right after writing to stream");
                }
            });

            Assert.False(txFileSystem.File.Exists(fileName));
        }

        [Fact]
        public void CreateTextOperation_OverwritingExistingFile_RollbackRestoresOriginalContents()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText("/tmp/existing.txt", "original text");

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    using (var writer = txFileSystem.File.CreateText("/tmp/existing.txt"))
                    {
                        writer.Write("new text");
                    }

                    throw new InvalidOperationException("Trigger rollback");
                }
            }));

            // Assert
            Assert.True(mockFileSystem.File.Exists("/tmp/existing.txt"));
            Assert.Equal("original text", mockFileSystem.File.ReadAllText("/tmp/existing.txt"));
            Assert.Single(mockFileSystem.Directory.GetFiles("/tmp"));
        }

        private static string GetLoremIpsumText()
        {
            return @"
Lorem ipsum dolor sit amet, consectetur adipiscing elit. Maecenas ac nisi quis est semper interdum a at ligula. Fusce aliquet mauris at lacus ornare, eu fermentum metus eleifend. Sed fringilla pretium felis, ut convallis tortor dignissim ac. Donec dapibus, enim quis gravida dignissim, elit purus dictum dolor, facilisis rutrum ante eros id enim. Nam nulla risus, viverra egestas feugiat sit amet, pellentesque vitae ante. Nam efficitur, lacus in condimentum fringilla, tellus elit vehicula leo, at dictum erat turpis id purus. Donec ac nunc quis metus scelerisque bibendum. Aenean faucibus sapien et ligula ornare, a bibendum turpis interdum. Nunc mollis ultricies ante vel bibendum. In hac habitasse platea dictumst. Nullam sit amet augue feugiat, vestibulum urna et, imperdiet arcu. Integer vitae libero ac erat pulvinar blandit tempus nec enim. Maecenas placerat sit amet massa in tincidunt. Donec molestie placerat libero eget tempus. Donec sed nisi magna.

Aliquam blandit velit ultricies, dignissim massa id, dapibus purus. Cras tempor feugiat tortor, at hendrerit ex. Phasellus sed enim ac justo consequat facilisis. Donec tellus magna, vulputate non varius sed, pellentesque congue sapien. Praesent tincidunt viverra tincidunt. Maecenas nec vulputate lectus. Suspendisse purus sapien, lacinia ut massa at, iaculis lobortis felis.
";
        }
    }
}

using Moq;
using TechNotesSearch.API.Contracts;
using TechNotesSearch.API.Helpers;
using TechNotesSearch.API.Services;
using TechNotesSearch.Data.Models;
using TechNotesSearch.Data.Repositories;

namespace TechNotesSearch.Tests.Services;

public class NoteServiceTests
{
    private static readonly DateTime FixedDate = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly Mock<INoteRepository> _repository = new();
    private readonly NoteService _sut;

    public NoteServiceTests()
    {
        _sut = new NoteService(_repository.Object);
    }

    private static Note BuildNote(bool isPinned = false, bool isArchived = false) =>
        new()
        {
            Id = Guid.NewGuid(),
            Title = "Original title",
            Content = "Original content",
            Tags = ["csharp"],
            EstimatedReadMinutes = 1,
            IsPinned = isPinned,
            IsArchived = isArchived,
            CreatedAt = FixedDate,
            UpdatedAt = FixedDate,
        };

    private void ArrangeNoteExists(Note note) =>
        _repository
            .Setup(r => r.GetByIdAsync(note.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(note);

    private void ArrangeNoteMissing(Guid id) =>
        _repository
            .Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Note?)null);

    private void ArrangeGetAll(List<Note> items, int totalCount) =>
        _repository
            .Setup(r => r.GetAllAsync(It.IsAny<GetNotesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((items, totalCount));

    private void AssertNothingPersisted()
    {
        _repository.Verify(
            r => r.UpdateAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private void AssertPersistedOnce(Note note)
    {
        _repository.Verify(r => r.UpdateAsync(note, It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_PersistsNoteWithExpectedValues()
    {
        // Arrange
        var request = new CreateNoteRequest
        {
            Title = "  My title  ",
            Content = "Some content #dotnet",
            Tags = ["csharp"],
        };

        Note? savedNote = null;
        _repository
            .Setup(r => r.AddAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .Callback<Note, CancellationToken>((n, _) => savedNote = n);

        var before = DateTime.UtcNow;

        // Act
        await _sut.CreateAsync(request);

        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(savedNote);
        Assert.NotEqual(Guid.Empty, savedNote.Id);
        Assert.Equal("My title", savedNote.Title);
        Assert.Equal(request.Content, savedNote.Content);
        Assert.Equal(MarkdownHelper.MergeTags(request.Tags, request.Content), savedNote.Tags);
        Assert.Equal(
            MarkdownHelper.CalculateReadTime(request.Content),
            savedNote.EstimatedReadMinutes
        );
        Assert.False(savedNote.IsPinned);
        Assert.False(savedNote.IsArchived);
        Assert.Equal(savedNote.CreatedAt, savedNote.UpdatedAt);
        Assert.InRange(savedNote.CreatedAt, before, after);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsResponseMatchingPersistedNote()
    {
        // Arrange
        var request = new CreateNoteRequest
        {
            Title = "Title",
            Content = "Content",
            Tags = ["tag"],
        };

        Note? savedNote = null;
        _repository
            .Setup(r => r.AddAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .Callback<Note, CancellationToken>((n, _) => savedNote = n);

        // Act
        var response = await _sut.CreateAsync(request);

        // Assert
        Assert.NotNull(savedNote);
        Assert.Equal(savedNote.Id, response.Id);
        Assert.Equal(savedNote.Title, response.Title);
        Assert.Equal(savedNote.Content, response.Content);
        Assert.Equal(savedNote.Tags, response.Tags);
        Assert.Equal(savedNote.EstimatedReadMinutes, response.EstimatedReadMinutes);
        Assert.Equal(savedNote.CreatedAt, response.CreatedAt);
        Assert.Equal(savedNote.UpdatedAt, response.UpdatedAt);
        Assert.False(response.IsPinned);
        Assert.False(response.IsArchived);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_AddsNoteThenSavesChanges()
    {
        // Arrange
        var request = new CreateNoteRequest { Title = "Title", Content = "Content" };

        var calls = new List<string>();
        _repository
            .Setup(r => r.AddAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .Callback(() => calls.Add("Add"));
        _repository
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Callback(() => calls.Add("Save"));

        // Act
        await _sut.CreateAsync(request);

        // Assert
        Assert.Equal(["Add", "Save"], calls);
    }

    [Fact]
    public async Task GetAllAsync_EmptyQuery_AppliesDefaultValues()
    {
        // Arrange
        var query = new GetNotesQuery();
        ArrangeGetAll([], 0);

        // Act
        await _sut.GetAllAsync(query);

        // Assert
        Assert.Equal(1, query.Page);
        Assert.Equal(20, query.PageSize);
        Assert.Equal("updatedAt", query.SortBy);
        Assert.Equal("desc", query.SortDirection);
        Assert.False(query.IncludeArchived);
        _repository.Verify(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ExplicitValues_AreNotOverwrittenByDefaults()
    {
        // Arrange
        var query = new GetNotesQuery
        {
            Page = 2,
            PageSize = 10,
            SortBy = "title",
            SortDirection = "asc",
            IncludeArchived = true,
        };
        ArrangeGetAll([], 0);

        // Act
        await _sut.GetAllAsync(query);

        // Assert
        Assert.Equal(2, query.Page);
        Assert.Equal(10, query.PageSize);
        Assert.Equal("title", query.SortBy);
        Assert.Equal("asc", query.SortDirection);
        Assert.True(query.IncludeArchived);
    }

    [Theory]
    [InlineData(-3, 1)]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(7, 7)]
    public async Task GetAllAsync_PageValue_IsClampedToMinimumOfOne(int page, int expectedPage)
    {
        // Arrange
        var query = new GetNotesQuery { Page = page };
        ArrangeGetAll([], 0);

        // Act
        var response = await _sut.GetAllAsync(query);

        // Assert
        Assert.Equal(expectedPage, query.Page);
        Assert.Equal(expectedPage, response.Page);
    }

    [Theory]
    [InlineData(-5, 1)]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(50, 50)]
    [InlineData(100, 100)]
    [InlineData(101, 100)]
    [InlineData(1000, 100)]
    public async Task GetAllAsync_PageSizeValue_IsClampedBetweenOneAndOneHundred(
        int pageSize,
        int expectedPageSize
    )
    {
        // Arrange
        var query = new GetNotesQuery { PageSize = pageSize };
        ArrangeGetAll([], 0);

        // Act
        var response = await _sut.GetAllAsync(query);

        // Assert
        Assert.Equal(expectedPageSize, query.PageSize);
        Assert.Equal(expectedPageSize, response.PageSize);
    }

    [Fact]
    public async Task GetAllAsync_RepositoryReturnsItems_ReturnsMappedPagedResponse()
    {
        // Arrange
        var notes = new List<Note> { BuildNote(), BuildNote(isPinned: true) };
        notes[0].Title = "First";
        notes[1].Title = "Second";

        var query = new GetNotesQuery { Page = 2, PageSize = 20 };
        ArrangeGetAll(notes, 45);

        // Act
        var response = await _sut.GetAllAsync(query);

        // Assert
        Assert.Equal(2, response.Items.Count);
        Assert.Equal(["First", "Second"], response.Items.Select(i => i.Title));
        Assert.Equal(notes.Select(n => n.Id), response.Items.Select(i => i.Id));
        Assert.True(response.Items[1].IsPinned);
        Assert.Equal(2, response.Page);
        Assert.Equal(20, response.PageSize);
        Assert.Equal(45, response.TotalCount);
        Assert.Equal(3, response.TotalPages);
        Assert.True(response.HasPreviousPage);
        Assert.True(response.HasNextPage);
    }

    [Fact]
    public async Task GetAllAsync_RepositoryReturnsNothing_ReturnsEmptyPage()
    {
        // Arrange
        var query = new GetNotesQuery();
        ArrangeGetAll([], 0);

        // Act
        var response = await _sut.GetAllAsync(query);

        // Assert
        Assert.Empty(response.Items);
        Assert.Equal(0, response.TotalCount);
        Assert.Equal(0, response.TotalPages);
        Assert.False(response.HasPreviousPage);
        Assert.False(response.HasNextPage);
    }

    [Fact]
    public async Task GetByIdAsync_NoteExists_ReturnsMappedResponse()
    {
        // Arrange
        var note = BuildNote(isPinned: true);
        ArrangeNoteExists(note);

        // Act
        var response = await _sut.GetByIdAsync(note.Id);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(note.Id, response.Id);
        Assert.Equal(note.Title, response.Title);
        Assert.Equal(note.Content, response.Content);
        Assert.Equal(note.Tags, response.Tags);
        Assert.True(response.IsPinned);
        Assert.Equal(note.CreatedAt, response.CreatedAt);
        Assert.Equal(note.UpdatedAt, response.UpdatedAt);
    }

    [Fact]
    public async Task GetByIdAsync_NoteDoesNotExist_ReturnsNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        ArrangeNoteMissing(id);

        // Act
        var response = await _sut.GetByIdAsync(id);

        // Assert
        Assert.Null(response);
    }

    [Fact]
    public async Task UpdateAsync_NoteExists_UpdatesFieldsAndPersists()
    {
        // Arrange
        var note = BuildNote(isPinned: true);
        ArrangeNoteExists(note);

        var request = new UpdateNoteRequest
        {
            Title = "  New title  ",
            Content = "New content #docker",
            Tags = ["devops"],
        };
        var before = DateTime.UtcNow;

        // Act
        var response = await _sut.UpdateAsync(note.Id, request);

        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(response);
        Assert.Equal("New title", note.Title);
        Assert.Equal(request.Content, note.Content);
        Assert.Equal(MarkdownHelper.MergeTags(request.Tags, request.Content), note.Tags);
        Assert.Equal(MarkdownHelper.CalculateReadTime(request.Content), note.EstimatedReadMinutes);
        Assert.InRange(note.UpdatedAt, before, after);
        AssertPersistedOnce(note);
    }

    [Fact]
    public async Task UpdateAsync_NoteExists_DoesNotChangeIdCreatedAtOrFlags()
    {
        // Arrange
        var note = BuildNote(isPinned: true, isArchived: false);
        var originalId = note.Id;
        ArrangeNoteExists(note);

        var request = new UpdateNoteRequest { Title = "New title", Content = "New content" };

        // Act
        var response = await _sut.UpdateAsync(note.Id, request);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(originalId, response.Id);
        Assert.Equal(FixedDate, response.CreatedAt);
        Assert.True(response.IsPinned);
        Assert.False(response.IsArchived);
    }

    [Fact]
    public async Task UpdateAsync_NoteExists_ReturnsUpdatedResponse()
    {
        // Arrange
        var note = BuildNote();
        ArrangeNoteExists(note);
        var request = new UpdateNoteRequest { Title = "New title", Content = "New content" };

        // Act
        var response = await _sut.UpdateAsync(note.Id, request);

        // Assert
        Assert.NotNull(response);
        Assert.Equal("New title", response.Title);
        Assert.Equal("New content", response.Content);
        Assert.Equal(note.UpdatedAt, response.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_NoteDoesNotExist_ReturnsNullAndDoesNotPersist()
    {
        // Arrange
        var id = Guid.NewGuid();
        ArrangeNoteMissing(id);
        var request = new UpdateNoteRequest { Title = "Title", Content = "Content" };

        // Act
        var response = await _sut.UpdateAsync(id, request);

        // Assert
        Assert.Null(response);
        AssertNothingPersisted();
    }

    [Fact]
    public async Task DeleteAsync_NoteDeleted_SavesChangesAndReturnsTrue()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repository.Setup(r => r.DeleteAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        Assert.True(result);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NoteNotFound_ReturnsFalseWithoutSaving()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repository
            .Setup(r => r.DeleteAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        Assert.False(result);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PinAsync_NoteDoesNotExist_ReturnsNullAndDoesNotPersist()
    {
        // Arrange
        var id = Guid.NewGuid();
        ArrangeNoteMissing(id);

        // Act
        var response = await _sut.PinAsync(id);

        // Assert
        Assert.Null(response);
        AssertNothingPersisted();
    }

    [Fact]
    public async Task PinAsync_NoteAlreadyPinned_ReturnsNoteWithoutPersisting()
    {
        // Arrange
        var note = BuildNote(isPinned: true);
        ArrangeNoteExists(note);

        // Act
        var response = await _sut.PinAsync(note.Id);

        // Assert
        Assert.NotNull(response);
        Assert.True(response.IsPinned);
        Assert.Equal(FixedDate, response.UpdatedAt);
        AssertNothingPersisted();
    }

    [Fact]
    public async Task PinAsync_NoteNotPinned_PinsNoteAndPersists()
    {
        // Arrange
        var note = BuildNote(isPinned: false);
        ArrangeNoteExists(note);
        var before = DateTime.UtcNow;

        // Act
        var response = await _sut.PinAsync(note.Id);

        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(response);
        Assert.True(response.IsPinned);
        Assert.True(note.IsPinned);
        Assert.InRange(note.UpdatedAt, before, after);
        AssertPersistedOnce(note);
    }

    [Fact]
    public async Task UnpinAsync_NoteDoesNotExist_ReturnsNullAndDoesNotPersist()
    {
        // Arrange
        var id = Guid.NewGuid();
        ArrangeNoteMissing(id);

        // Act
        var response = await _sut.UnpinAsync(id);

        // Assert
        Assert.Null(response);
        AssertNothingPersisted();
    }

    [Fact]
    public async Task UnpinAsync_NoteNotPinned_ReturnsNoteWithoutPersisting()
    {
        // Arrange
        var note = BuildNote(isPinned: false);
        ArrangeNoteExists(note);

        // Act
        var response = await _sut.UnpinAsync(note.Id);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.IsPinned);
        Assert.Equal(FixedDate, response.UpdatedAt);
        AssertNothingPersisted();
    }

    [Fact]
    public async Task UnpinAsync_NotePinned_UnpinsNoteAndPersists()
    {
        // Arrange
        var note = BuildNote(isPinned: true);
        ArrangeNoteExists(note);
        var before = DateTime.UtcNow;

        // Act
        var response = await _sut.UnpinAsync(note.Id);

        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(response);
        Assert.False(response.IsPinned);
        Assert.False(note.IsPinned);
        Assert.InRange(note.UpdatedAt, before, after);
        AssertPersistedOnce(note);
    }

    [Fact]
    public async Task ArchiveAsync_NoteDoesNotExist_ReturnsNullAndDoesNotPersist()
    {
        // Arrange
        var id = Guid.NewGuid();
        ArrangeNoteMissing(id);

        // Act
        var response = await _sut.ArchiveAsync(id);

        // Assert
        Assert.Null(response);
        AssertNothingPersisted();
    }

    [Fact]
    public async Task ArchiveAsync_NoteAlreadyArchived_ReturnsNoteWithoutPersisting()
    {
        // Arrange
        var note = BuildNote(isArchived: true);
        ArrangeNoteExists(note);

        // Act
        var response = await _sut.ArchiveAsync(note.Id);

        // Assert
        Assert.NotNull(response);
        Assert.True(response.IsArchived);
        Assert.Equal(FixedDate, response.UpdatedAt);
        AssertNothingPersisted();
    }

    [Fact]
    public async Task ArchiveAsync_NoteNotArchived_ArchivesNoteAndPersists()
    {
        // Arrange
        var note = BuildNote(isArchived: false);
        ArrangeNoteExists(note);
        var before = DateTime.UtcNow;

        // Act
        var response = await _sut.ArchiveAsync(note.Id);

        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(response);
        Assert.True(response.IsArchived);
        Assert.True(note.IsArchived);
        Assert.InRange(note.UpdatedAt, before, after);
        AssertPersistedOnce(note);
    }

    [Fact]
    public async Task ArchiveAsync_PinnedNote_UnpinsNoteWhenArchiving()
    {
        // Arrange
        var note = BuildNote(isPinned: true, isArchived: false);
        ArrangeNoteExists(note);

        // Act
        var response = await _sut.ArchiveAsync(note.Id);

        // Assert
        Assert.NotNull(response);
        Assert.True(response.IsArchived);
        Assert.False(response.IsPinned);
        Assert.False(note.IsPinned);
    }

    [Fact]
    public async Task UnarchiveAsync_NoteDoesNotExist_ReturnsNullAndDoesNotPersist()
    {
        // Arrange
        var id = Guid.NewGuid();
        ArrangeNoteMissing(id);

        // Act
        var response = await _sut.UnarchiveAsync(id);

        // Assert
        Assert.Null(response);
        AssertNothingPersisted();
    }

    [Fact]
    public async Task UnarchiveAsync_NoteNotArchived_ReturnsNoteWithoutPersisting()
    {
        // Arrange
        var note = BuildNote(isArchived: false);
        ArrangeNoteExists(note);

        // Act
        var response = await _sut.UnarchiveAsync(note.Id);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.IsArchived);
        Assert.Equal(FixedDate, response.UpdatedAt);
        AssertNothingPersisted();
    }

    [Fact]
    public async Task UnarchiveAsync_NoteArchived_UnarchivesNoteAndPersists()
    {
        // Arrange
        var note = BuildNote(isArchived: true);
        ArrangeNoteExists(note);
        var before = DateTime.UtcNow;

        // Act
        var response = await _sut.UnarchiveAsync(note.Id);

        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(response);
        Assert.False(response.IsArchived);
        Assert.False(note.IsArchived);
        Assert.False(note.IsPinned);
        Assert.InRange(note.UpdatedAt, before, after);
        AssertPersistedOnce(note);
    }
}

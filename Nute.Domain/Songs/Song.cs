using Nute.Domain.Songs.Exceptions;

namespace Nute.Domain.Songs;

public sealed class Song : IEquatable<Song>, IComparable<Song>
{
    public string Path { get; }
    public string Artist { get; }
    public string Album { get; }
    public string Title { get; }
    public uint Track { get; }
    public uint Year { get; }

    private Song(string path, string artist, string album, string title, uint year, uint track)
    {
        Path = path;
        Artist = artist;
        Album = album;
        Title = title;
        Track = track;
        Year = year;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Song);
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }

    public bool Equals(Song? other)
    {
        throw new NotImplementedException();
    }

    public int CompareTo(Song? other)
    {
        if (other is null)
        {
            return 1;
        }

        if (Year < other.Year)
        {
            return -1;
        }

        if (Year > other.Year)
        {
            return 1;
        }

        if (Artist != other.Artist)
        {
            return string.Compare(Artist, other.Artist, StringComparison.Ordinal);
        }

        if (Album != other.Album)
        {
            return string.Compare(Album, other.Album, StringComparison.Ordinal);
        }

        if (Track < other.Track)
        {
            return -1;
        }

        if (Track > other.Track)
        {
            return 1;
        }

        if (Title != other.Title)
        {
            return string.Compare(Title, other.Title, StringComparison.Ordinal);
        }

        return 0;
    }

    public static Song Parse(string path)
    {
        if (string.IsNullOrEmpty(path) || path is " ")
        {
            throw new SongFilePathIsInvalidDomainException($"{path} is Not a Valid Path.");
        }

        if (!File.Exists(path))
        {
            throw new SongFileNotExistDomainException($"{path} Doesn't Exist.");
        }

        var songFile = TagLib.File.Create(path: path);
        return new Song(
            path: path,
            artist: songFile.Tag.FirstAlbumArtist,
            album: songFile.Tag.Album,
            title: songFile.Tag.Title,
            year: songFile.Tag.Year,
            track: songFile.Tag.Track
        );
    }
}

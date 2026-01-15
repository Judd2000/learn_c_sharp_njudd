using System;

namespace GarbageCollection;

public class Song
{
    public string Artist {get; set;}

    public string TrackName {get; set;}

    public double TrackLength {get;set;}
}

public class AllTracks {
    // max 10,000 songs
    private Song[] _allSongs = new Song[10000];

    public string Name {get;set;} = "";

    public AllTracks() {
        // fill the array here
        Console.WriteLine("Those songs are filled up, trust.");
    }

    public AllTracks(string name) {
        Name = name;
    }
}

public class MediaPlayer {
    public void Play() {}
    public void Pause() {}
    public void Stop() {}
    private Lazy<AllTracks> _allSongs = new Lazy<AllTracks>(); // .NET has us covered with Lazy<> and .Value

    // uses default constructor. What if we want to use a non-default constructor?

    private Lazy<AllTracks> _allSongsNonDefault = new Lazy<AllTracks>(() => {
        // return the call to the constructor you want to use. Allows pre-processing as well.
        return new AllTracks("named");
    });

    public AllTracks GetAllTracks() {
        // there are cases that the user may not need to see all of those tracks. How do we prevent them from occupying memory?
        return _allSongs.Value;
    }

    public AllTracks GetAllTracks_Custom() {
        return _allSongsNonDefault.Value;
    }
}

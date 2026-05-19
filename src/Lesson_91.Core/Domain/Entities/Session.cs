using Lesson_91.Core.Domain.Exceptions;

namespace Lesson_91.Core.Domain.Entities;

public sealed class Session
{
    public int Id { get; }

    private readonly Seat[] _seats;

    public IReadOnlyCollection<Seat> Seats => _seats;

    public Session(int id, IEnumerable<Seat> seats)
    {
        Id = id;
        _seats = BuildSeatsArray(seats);
    }

    private static Seat[] BuildSeatsArray(IEnumerable<Seat> seats)
    {
        var array = seats.ToArray();
        for (var i = 0; i < array.Length; i++)
        {
            if (array[i] is null)
                throw new ArgumentNullException(nameof(seats), $"Объект места на {i} позиции был null");
        }

        return array;
    }

    public BoughtSeat Buy(int place, int clientId)
    {
        var (seat, index) = FindSeatByPlace(place);
        var bought = seat.Buy(clientId);
        if (ReferenceEquals(bought, seat))
            throw new SeatBoughtException(clientId);

        _seats[index] = bought;
        return bought;
    }

    public BookedSeat Book(int place, int clientId)
    {
        var (seat, index) = FindSeatByPlace(place);
        var booked = seat.Book(clientId);
        if (ReferenceEquals(booked, seat))
            throw new SeatBookedException(clientId);

        _seats[index] = booked;
        return booked;
    }

    private (Seat Seat, int Index) FindSeatByPlace(int place)
    {
        for (var i = 0; i < _seats.Length; i++)
        {
            if (_seats[i].Number == place)
                return (_seats[i], i);
        }

        throw new SeatNotFoundException(place);
    }
}

using Lesson_91.Core.Domain.Entities;

namespace Lesson_91.Core.Application.Abstractions;

public interface ISeatVisitor<out T>
{
    T Visit(FreeSeat seat);
    T Visit(BookedSeat seat);
    T Visit(BoughtSeat seat);
}

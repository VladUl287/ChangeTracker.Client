using Npgsql;
using System.Data.Common;
using System.Runtime.CompilerServices;

namespace Tracker.Npgsql.Extensions;

internal static class ReaderExtensions
{
    private const long PostgresTimestampOffsetTicks = 630822816000000000L;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long GetTimestampTicks(this NpgsqlDataReader reader, int ordinal) =>
        reader.GetInt64(ordinal) * 10 + PostgresTimestampOffsetTicks;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long GetTimestampTicks(this DbDataReader reader, int ordinal) =>
        reader.GetInt64(ordinal) * 10 + PostgresTimestampOffsetTicks;
}

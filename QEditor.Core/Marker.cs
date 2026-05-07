using System;
using System.Collections.Generic;
using System.Text;

namespace QEditor.Core
{
    public class Marker : IEquatable<Marker>, IComparable<Marker>
    {
        public int Line { get; set; }
        public int Column { get; set; }
        public string Message { get; set; }
        public int Severity { get; set; }

        public int CompareTo(Marker other)
        {
            if (Line != other.Line)
            {
                return Line - other.Line;
            }
            if (Column != other.Column)
            {
                return Column - other.Column;
            }
            if (Severity != other.Severity)
            {
                return Severity - other.Severity;
            }
            return Message.CompareTo(other.Message);
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Marker);
        }

        public bool Equals(Marker other)
        {
            return other is not null &&
                   Line == other.Line &&
                   Column == other.Column &&
                   Message == other.Message &&
                   Severity == other.Severity;
        }

        public override int GetHashCode()
        {
            int hashCode = 939840772;
            hashCode = hashCode * -1521134295 + Line.GetHashCode();
            hashCode = hashCode * -1521134295 + Column.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Message);
            hashCode = hashCode * -1521134295 + Severity.GetHashCode();
            return hashCode;
        }

        public static bool operator ==(Marker left, Marker right)
        {
            return EqualityComparer<Marker>.Default.Equals(left, right);
        }

        public static bool operator !=(Marker left, Marker right)
        {
            return !(left == right);
        }
    }
}

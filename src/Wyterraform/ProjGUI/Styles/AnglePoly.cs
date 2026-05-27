using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace LxmfPOC.Styles
{
    public class AnglePoly : Shape
    {
        public static readonly StyledProperty<AngleSequence> TopLeftAnglesProperty =
            AvaloniaProperty.Register<AnglePoly, AngleSequence>(nameof(TopLeftAngles), new AngleSequence()); //new AngleSequence(new ObservableCollection<double>()));
        
        public AngleSequence TopLeftAngles
        {
            get => GetValue(TopLeftAnglesProperty);
            set => SetValue(TopLeftAnglesProperty, value);
        }


        public static readonly StyledProperty<AngleSequence> TopRightAnglesProperty =
            AvaloniaProperty.Register<AnglePoly, AngleSequence>(nameof(TopRightAngles), new AngleSequence()); //new AngleSequence(new ObservableCollection<double>()));
        
        public AngleSequence TopRightAngles
        {
            get => GetValue(TopRightAnglesProperty);
            set => SetValue(TopRightAnglesProperty, value);
        }


        public static readonly StyledProperty<AngleSequence> BottomRightAnglesProperty =
            AvaloniaProperty.Register<AnglePoly, AngleSequence>(nameof(BottomRightAngles), new AngleSequence()); //new AngleSequence(new ObservableCollection<double>()));
        
        public AngleSequence BottomRightAngles
        {
            get => GetValue(BottomRightAnglesProperty);
            set => SetValue(BottomRightAnglesProperty, value);
        }


        public static readonly StyledProperty<AngleSequence> BottomLeftAnglesProperty =
            AvaloniaProperty.Register<AnglePoly, AngleSequence>(nameof(BottomLeftAngles), new AngleSequence()); //new AngleSequence(new ObservableCollection<double>()));
        
        public AngleSequence BottomLeftAngles
        {
            get => GetValue(BottomLeftAnglesProperty);
            set => SetValue(BottomLeftAnglesProperty, value);
        }



        static readonly Control _LAYOUT_HELPER = new();
        static readonly MethodInfo _MeasureOverride;
        static readonly MethodInfo _ArrangeOverride;
        static AnglePoly()
        {
            _MeasureOverride = typeof(Control).GetMethod(nameof(MeasureOverride), BindingFlags.Instance | BindingFlags.NonPublic);
            _ArrangeOverride = typeof(Control).GetMethod(nameof(ArrangeOverride), BindingFlags.Instance | BindingFlags.NonPublic);
            
            //StretchProperty.OverrideDefaultValue<AnglePoly>(Stretch.Fill);
            AffectsGeometry<AnglePoly>(TopLeftAnglesProperty, TopRightAnglesProperty, BottomRightAnglesProperty, BottomLeftAnglesProperty, StrokeThicknessProperty);
            /*
            TopLeftAnglesProperty.Changed.AddClassHandler<AnglePoly>(OnAnglesPropertiesChanged);
            TopRightAnglesProperty.Changed.AddClassHandler<AnglePoly>(OnAnglesPropertiesChanged);
            BottomRightAnglesProperty.Changed.AddClassHandler<AnglePoly>(OnAnglesPropertiesChanged);
            BottomLeftAnglesProperty.Changed.AddClassHandler<AnglePoly>(OnAnglesPropertiesChanged);
            */
        }

        static void OnAnglesPropertiesChanged(AnglePoly sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (sender == null)
                return;
            
            if ((e.OldValue != null) && (e.OldValue is AngleSequence oldSeq))
            {
                oldSeq.CollectionChanged -= sender.OnAnglesCollectionsChanged;
            }

            if ((e.NewValue != null) && (e.NewValue is AngleSequence newSeq))
            {
                newSeq.CollectionChanged += sender.OnAnglesCollectionsChanged;
            }
        }

        protected void OnAnglesCollectionsChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            InvalidateGeometry();
        }

        protected override Size MeasureOverride(Size availableSize)
            => default;
            //=> (Size)_MeasureOverride.Invoke(_LAYOUT_HELPER, new object[] { availableSize });
        /*{

            
            IReadOnlyList<GeomAngle> tl = TopLeftAngles;
            double tlSumX = tl.Sum(a => a.Distance);
            double tlSumY = tl.Sum(a => a.ToPoint(false).Y);
            IReadOnlyList<GeomAngle> tr = TopRightAngles;
            double trSumX = tr.Sum(a => a.Distance);
            double trSumY = tr.Sum(a => a.ToPoint(false).Y);
            IReadOnlyList<GeomAngle> br = BottomRightAngles;
            double brSumX = br.Sum(a => a.Distance);
            double brSumY = br.Sum(a => a.ToPoint(false).Y);
            IReadOnlyList<GeomAngle> bl = BottomLeftAngles;
            double blSumX = bl.Sum(a => a.Distance);
            double blSumY = bl.Sum(a => a.ToPoint(false).Y);
            
            var anglesWidth = Math.Max(tlSumX + trSumX, brSumX + blSumX);
            var anglesHeight = tlSumY + trSumY + brSumY + blSumY;
            
            Size ret = default;
            return new Size(Math.Max(ret.Width, anglesWidth), Math.Max(ret.Height, anglesHeight));
        }*/
        protected override Size ArrangeOverride(Size finalSize)
            => (Size)_ArrangeOverride.Invoke(_LAYOUT_HELPER, new object[] { finalSize });
        /*
        protected override Size MeasureOverride(Size availableSize)
        {
            double topWidth = TopLeftAngles.Sum(a => a.Distance) + TopRightAngles.Sum(a => a.Distance);
            double bottomWidth = BottomRightAngles.Sum(a => a.Distance) + BottomLeftAngles.Sum(a => a.Distance);
            double targetWidth = Math.Max(topWidth, bottomWidth);

            var baseRet = base.MeasureOverride(availableSize);
            var baseWidth = baseRet.Width;
            if (double.IsNormal(baseWidth))
                return new Size(Math.Max(baseWidth, targetWidth), baseRet.Height);
            else
                return new Size(targetWidth, baseRet.Height);
        }
        */

        protected override Geometry CreateDefiningGeometry()
        {
            StreamGeometry ret = new StreamGeometry();

            var rect = new Rect(Bounds.Size); //.Deflate(StrokeThickness / 2);
            double totalWidth = rect.Width;
            double totalHeight = rect.Height;
            Debug.WriteLine($"GEOMETRY BOUNDS: {totalWidth},{totalHeight}");
            
            var tl = TopLeftAngles;
            var tr = TopRightAngles;
            var br = BottomRightAngles;
            var bl = BottomLeftAngles;
            double tlSumX = tl.Sum(a => a.Distance);
            double trSumX = tr.Sum(a => a.Distance);
            double brSumX = br.Sum(a => a.Distance);
            double blSumX = bl.Sum(a => a.Distance);
            /*
            double tlMinY = (tl.Count > 0) ? tl.Min(a => a.ToPoint(false).Y) : 0;
            double trMinY = (tr.Count > 0) ? tr.Min(a => a.ToPoint(false).Y) : 0;
            double brMinY = (br.Count > 0) ? br.Min(a => a.ToPoint(false).Y) : 0;
            double blMinY = (bl.Count > 0) ? bl.Min(a => a.ToPoint(false).Y) : 0;
            */
            /*
            double tlSumY = tl.Sum(a => a.ToYDistance());
            double trSumY = tr.Sum(a => a.ToYDistance());
            double brSumY = br.Sum(a => a.ToYDistance());
            double blSumY = bl.Sum(a => a.ToYDistance());
            */
            
            using (var ctx = ret.Open())
            {
#if NOPE
                Point pnt = new Point(0, 0);
                //ctx.BeginFigure(pnt, true);
                /*if (TL.Count() > 0)
                {
                    pnt = pnt.WithY(TL.ElementAt(0).GetTranslation(false, Orientation.Horizontal).Y);
                }

                ctx.BeginFigure(pnt, true);*/
                //NextAngleSeq(TL.Skip(1), false,
                
                /*ctx.BeginFigure(new Point(tl, tl), true);

                double lastY = tl;
                if (TL.Count() > 1)
                {
                    TL = TL.Skip(1);
                    NextAngleSeq(TL, angle => new Point(angle, angle), ctx, out _, out lastY);
                }

                double lastX = totalWidth - TRsum;
                ctx.LineTo(new Point(lastX, lastY));
                NextAngleSeq(TR, angle => new Point(lastX + angle, angle), ctx, out lastX, out lastY);

                ctx.LineTo(new Point(totalWidth, totalHeight));
                ctx.LineTo(new Point(0, totalHeight));*/
                NextAngleSeq(TL, false, Orientation.Horizontal, ctx, ref pnt);
                //pnt = new Point(pnt.X + (totalWidth - TRsum), pnt.Y);
                pnt = pnt.WithX(totalWidth - TRsum);
                ctx.LineTo(pnt);
                //NextAngleSeq(TR, false, Orientation.Horizontal, ctx, ref pnt);
                ctx.LineTo(new Point(totalWidth, totalHeight));
                ctx.LineTo(new Point(0, totalHeight));
                ctx.EndFigure(true);
#else
                /*double initY = -Math.Min(0, Math.Min(tlMinY, trMinY));
                if (tl.Count > 0)
                    initY += tl.FirstOrDefault().ToPoint(false).Y;
                Point pnt = new Point(0, initY);
                */
                double relativeY = -Math.Min(0, tl.GetNearestY());
                if (tl.Count > 0)
                    relativeY += Math.Max(0, tl.First().ToYDistance());
                /*{
                    double extra = tl.First().ToYDistance();
                    if (extra > 0)
                        relativeY += extra;
                }*/
                
                Point pnt = new Point(0, relativeY);
                ctx.BeginFigure(pnt, true);

                NextAngleSeq2(ctx, tl, ref pnt);
                
                pnt = pnt.WithX(totalWidth - trSumX);
                ctx.LineTo(pnt);
                
                NextAngleSeq2(ctx, tr, ref pnt);

                relativeY = -Math.Min(0, br.GetNearestY());
                if (br.Count > 0)
                    relativeY += Math.Max(0, br.First().ToYDistance());
                //relativeY = totalHeight - relativeY;
                pnt = pnt.WithY(totalHeight - relativeY);
                
                ctx.LineTo(pnt);

                NextAngleSeq2(ctx, br,  ref pnt, true);
                
                pnt = pnt.WithX(blSumX);
                ctx.LineTo(pnt);
                
                NextAngleSeq2(ctx, bl, ref pnt, true);

                ctx.EndFigure(true);
#endif
            }

            return ret;
        }

        void NextAngleSeq2(StreamGeometryContext ctx, IReadOnlyList<GeomAngle> angles, ref Point pnt, bool below = false)
        {
            if (angles.Count <= 0)
                return;
            
            foreach (GeomAngle angle in angles)
            {
                Debug.WriteLine($"angle: {angle.Direction}, {angle.Distance}");
                pnt += angle.ToPoint(below);
                ctx.LineTo(pnt);
            }
        }

        void NextAngleSeq(IEnumerable<GeomAngle> angles, bool farSide, Orientation orientation, StreamGeometryContext ctx, ref Point pnt)
            => NextAngleSeq(angles, farSide, orientation, ctx, ref pnt, false, false);
        void NextAngleSeq(IEnumerable<GeomAngle> angles, bool farSide, Orientation orientation, StreamGeometryContext ctx, ref Point pnt, bool begin, bool isFilled)
        {
            IEnumerable<GeomAngle> geomAngles = angles;
            if (geomAngles.Count() <= 0)
                return;
            
            var first = geomAngles.First();
            //var trans = 
            
            /*if (orientation == Orientation.Horizontal)
                pnt = pnt.WithY(pnt.Y + trans.Y);
            else
                pnt = pnt.WithX(pnt.X + trans.X);*/
            
            if (begin)
            {
                NextGeomAngle(first, farSide, orientation, ref pnt);
                ctx.BeginFigure(pnt, isFilled);
                geomAngles = geomAngles.Skip(1);
            }

            foreach (GeomAngle angle in geomAngles)
            {
                NextGeomAngle(angle, farSide, orientation, ref pnt);
                ctx.LineTo(pnt);
            }
        }

        void NextGeomAngle(GeomAngle angle, bool farSide, Orientation orientation, ref Point pnt)
        {
            if (farSide)
                angle.GetFarTranslation(orientation, Bounds.Size, ref pnt); //(false, orientation);
            else
                angle.GetNearTranslation(orientation, ref pnt);
        }
        /*void NextAngleSeq(IEnumerable<GeomAngle> angles, Func<GeomAngle, Point> getPoint, StreamGeometryContext ctx, out double lastX, out double lastY)
        {
            lastX = 0;
            lastY = 0;
            if (angles.Count() <= 0)
                return;
            foreach (GeomAngle angle in angles)
            {
                var pnt = getPoint(angle);
                lastX = pnt.X;
                lastY = pnt.Y;
                ctx.LineTo(pnt);
            }
        }*/
    }

    public enum AngleDirection
    {
        UpOrLeft,
        DownOrRight,
        Straight,
    }


    public /*readonly struct*/ class AngleSequence : ObservableCollection<GeomAngle>//, IEquatable<AngleSequence>
    {
        /*private readonly ObservableCollection<double> _angles;
        public ObservableCollection<double> Angles => _angles;
        
        public AngleSequence(ObservableCollection<double> angles)
        {
            if (angles == null)
                _angles = new ObservableCollection<double>();
            else
                _angles = angles;
        }

        public bool Equals(AngleSequence other)
        {
            if (_angles.Count != other._angles.Count)
                return false;
            
            
            for (int i = 0; i < _angles.Count; i++)
            {
                if (_angles[i] != other._angles[i])
                {
                    return false;
                    break;
                }
            }
            return true;
        }*/

        public AngleSequence()
            : base()
        { }

        public AngleSequence(IEnumerable<GeomAngle> sequence)
            : base(sequence)
        { }

        public double GetNearestY()
        {
            if (Count <= 0)
                return 0;
            
            
            double total = 0; //this.First().ToYDistance();
            double ret = total;
            foreach (var pnt in this) //this.Skip(1))
            {
                total += pnt.ToYDistance();
                if (total < ret)
                    ret = total;
            }
            return ret;
        }

        public double GetFurthestY()
        {
            if (Count <= 0)
                return 0;
            
            
            double total = this.First().ToYDistance();
            double ret = total;
            foreach (var pnt in this.Skip(1))
            {
                total += pnt.ToYDistance();
                if (total > ret)
                    ret = total;
            }
            return ret;
        }


        public static AngleSequence Parse(string text)
        {
            List<GeomAngle> geomAngles = new();
            int textLength = text.Length;
            string geomAngleStr = string.Empty;
            for (int i = 0; i < textLength; i++)
            {
                char iChar = text[i];
                geomAngleStr += iChar;
                
                if (GeomAngle._DIRECTION_CHARS.Contains(iChar))
                {
                    geomAngles.Add(GeomAngle.Parse(geomAngleStr));
                    geomAngleStr = string.Empty;
                }
            }
            return new AngleSequence(geomAngles);
            /*string inText = text.Replace(',', ' ');
            string[] tSeg = { inText };
            if (inText.Contains(' '))
                tSeg = inText.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            
            
            GeomAngle[] geomAngles = new GeomAngle[tSeg.Length];
            for (int si = 0; si < tSeg.Length; si++)
            {
                string geomSegStr = tSeg[si];
                //char first = geomSegStr[0];
                geomAngles[si] = GeomAngle.Parse(geomSegStr);
                //new GeomAngle(/*ENUM* /, double.Parse(geomSegStr.Skip(1)));
            }
            
            return new AngleSequence(geomAngles);*/
        }
    }

    public readonly struct GeomAngle
    {
        readonly double _distance;
        public double Distance => _distance;
        readonly AngleDirection _direction;
        public AngleDirection Direction => _direction;

        readonly double _yDistance;
        readonly Point _point;
        readonly Point _inversePoint;
        public GeomAngle(double distance, AngleDirection direction)
        {
            _distance = distance;
            _direction = direction;
            
            _yDistance = 0;
            
            if (_direction == AngleDirection.UpOrLeft)
                _yDistance = -_distance;
            else if (_direction == AngleDirection.DownOrRight)
                _yDistance = _distance;
            
            _point = new Point(_distance, _yDistance);
            _inversePoint = new Point(-_distance, -_yDistance);
        }

        
        private (double X, double Y) GetTranslationAxes(Orientation orientation, Point pnt) //, double extent)
        {
            
            double dist = Distance;
            double y = dist;
            double x = pnt.X + dist;

            bool isHorizontal = orientation == Orientation.Horizontal;
            return
            (
                isHorizontal ? x : y,
                isHorizontal ? y : x
            );
        }

        public Point ToPoint(bool below)
            => below
                ? _inversePoint
                : _point
            ;
        
        public double ToYDistance()
            => _yDistance;

        public void GetNearTranslation(Orientation orientation, ref Point pnt) //, double extent)
        {
            var newPos = GetTranslationAxes(orientation, pnt);
            pnt = new Point(newPos.X, newPos.Y);
        }

        public void GetFarTranslation(Orientation orientation, Size size, ref Point pnt)
        {
            Point inversePoint = new Point(size.Width - pnt.X, size.Height - pnt.Y);
            var newPos = GetTranslationAxes(orientation, inversePoint);
            pnt = new Point(newPos.X - pnt.X, newPos.Y - pnt.Y); //new Point(newPos.X, newPos.Y);
            /*double along = Distance;
            double across = extent;
            bool isVert = orientation == Orientation.Horizontal;*/

                //_distance

            /*double x = _distance;
            if (!farSide)
                x *= -1;
            
            double y = x;
            if (_direction == AngleDirection.UpOrLeft)
                y *= -1;
            else if (_direction == AngleDirection.Straight)
            {
                if (orientation == Orientation.Vertical)
                    x = 0;
                else
                    y = 0;
            }*/
            //return new Vector(x, y);
        }

        
        
        internal static readonly IReadOnlyList<char> _DIRECTION_CHARS = new List<char>()
        {
            '/',
            '\\',
            '_',
            '|',
        }.AsReadOnly();

        static readonly Dictionary<char, AngleDirection> _CHAR_TO_DIRECTION = new Dictionary<char, AngleDirection>()
        {
            { _DIRECTION_CHARS[0], AngleDirection.UpOrLeft },
            { _DIRECTION_CHARS[1], AngleDirection.DownOrRight },
            { _DIRECTION_CHARS[2], AngleDirection.Straight },
            { _DIRECTION_CHARS[3], AngleDirection.Straight },
        };
        public static GeomAngle Parse(string text)
        {
            string distStr = text;
            AngleDirection direction = AngleDirection.Straight;
            
            char direcChar = text.Last();
            if (_CHAR_TO_DIRECTION.TryGetValue(direcChar, out AngleDirection direc))
            {
                direction = direc;
                
                distStr = distStr.TrimEnd(direcChar);
            }
            
            double dist = double.Parse(distStr);
            return new GeomAngle(dist, direc);
        }

        /*public static AngleDirection ParseDirection(char ch)
        {
            if (ch ==)
            {
                char ch = text[0];
            }
        }*/
    }
}
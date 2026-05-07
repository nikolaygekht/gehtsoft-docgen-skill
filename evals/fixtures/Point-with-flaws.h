#pragma once

namespace mylib {

/// A 2D point.
class Point {
public:
    /**
     * @brief Constructs a point.
     * @param a The x coordinate.
     * @param y The y coordinate.
     */
    Point(double x, double y);

    /**
     * Computes the distance to another point.
     * @param other The other point.
     * @result The Euclidean distance.
     */
    double distanceTo(const Point& other) const;

    /**
     * @brief Sets the coordinates.
     * @param x  The new x coord.
     * @param y  The new y coord.
     * @throws std::invalid_argument If either coordinate is NaN.
     */
    void setCoords(double x, double y);

    double x() const;
    double y() const;
};

}

# Physics Drone - Cargo

Group members:
Maxim Ovcharenko

## Validation

### Part 2 - Water Waves
To test the waves we set amplitude = 0.3 m, frequency = 0.5 Hz and wavelength = 6 m on a 100x100 water mesh (130x130 m) and logged one vertex's y-position over time in the console.
- The y-coordinate went between -0.300 m and +0.300 m (for example 0.295 m at 19.89 s, 0.292 m at 19.91 s), which matches the set amplitude.
- One full cycle took 2.0 s, matching 1 / 0.5 = 2.0 s.
- The distance between two wave crests was 6 m as expected.

### Part 3 - Elastic Rope (Hooke's Law)
We tested the rope with 6 spheres (top one fixed, 5 movable with mass = 2 kg, linear damping = 2, k = 1000 N/m, rest length = 0.5 m) and logged the link distances when the rope hung still:
- Top link distance: 0.598 m (longest)
- Bottom link distance: 0.520 m (shortest)
- Top link stretch: 0.0981 m, which matches Hooke's law: (5 * 2 * 9.81) / 1000 = 0.0981 m.
- When moving the drone sideways and stopping, the rope swung and settled back to hanging straight down because of the damping.

### Part 4 - Drone Control & Altitude Stabilisation
We logged the drone's altitude, vertical velocity, tilt angle and thrust while tilting with the arrow keys without pressing W or S (drone mass = 100 kg + 10 kg rope = 110 kg):
- Tilt 0.0 deg: Y = 35.36 m, thrust = 1079.1 N (110 * 9.81 / cos(0) = 1079.1 N)
- Tilt 15.3 deg: Y = 35.36 m, thrust = 1118.6 N (110 * 9.81 / cos(15.3) = 1118.7 N)
- Tilt 25.0 deg: Y = 35.35 m, thrust = 1190.7 N (110 * 9.81 / cos(25) = 1190.7 N)

The altitude stayed almost completely constant while tilted. When we picked up a crate without pressing W, the extra weight made the drone sink downwards until we pressed W.

### Part 6 - Forces & Rope Breaking
We set the breaking limit to 1800 N and checked the force shown on screen:
- With no crate hanging still, the force was 98.1 N (10 kg rope * 9.81).
- With a 50 kg crate hanging still, expected static force is (50 + 10) * 9.81 = 588.6 N. When lifting and accelerating the 50 kg crate upwards with W, the force rose to 1254.6 N (still below 1800 N so it did not break).
- When the force went over 1800 N (too much weight or too fast upward acceleration), the rope broke immediately, the lower part fell down and the Game Over scene loaded.

shaders = \
	Analytic\ Normals\ 3D.fs \
	CA\ Molecular\ dynamics.fs \
	Cell\ system\ 2.fs \
	circle\ dithering.fs \
	Colormap.fs \
	Domain-warped\ FBM\ noise.fs \
	Endless\ living\ creature.fs \
	Ether.fs \
	Everflow.fs \
	expansive\ reaction-diffusion.fs \
	Gaussian\ SmoothLife.fs \
	Iterated\ function\ system.fs \
	Le\ Vortex.fs \
	Lorenz\ system.fs \
	MattiasCRT.fs \
	Mountain\ Structures.fs \
	Mountains.fs \
	notebook\ drawings.fs \
	oscilloscope\ analysis\ luminance.fs \
	Palettes.fs \
	Path\ traced\ GI.fs \
	Physarum\ Polycephalum\ Simulation.fs \
	Rainier\ mood.fs \
	Random\ slime\ mold\ generator.fs \
	Shattered\ Crystal.fs \
	spilled.fs \
	Strange\ Cloud.fs \
	Suture\ Fluid.fs \
	The\ Weave.fs \
	Transparent\ Cube\ Field.fs

all: $(shaders)

LYGIA_NOTICE = This file may include code from LYGIA (https://github.com/patriciogonzalezvivo/lygia).
REPOSITORY = Visit https://github.com/nwhetsell/isf-shaders for commented code and license information.

CLANG_OPTIONS = --preprocess --no-line-commands -fdirectives-only --language=c

Analytic\ Normals\ 3D.fs: Analytic\ Normals\ 3D.glsl
	cd lygia; git apply ../'Analytic Normals 3D.patch'
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) -D__VERSION__=300 "$<")" > "$@"
	cd lygia; git reset --hard
CA\ Molecular\ dynamics.fs: CA\ Molecular\ dynamics.glsl lygia-additions/gaussian.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Cell\ system\ 2.fs: Cell\ system\ 2.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
circle\ dithering.fs: circle\ dithering.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Colormap.fs: Colormap.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Domain-warped\ FBM\ noise.fs: Domain-warped\ FBM\ noise.glsl lygia-additions/gnoise.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Endless\ living\ creature.fs: Endless\ living\ creature.glsl lygia-additions/opRepeat.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) -D__VERSION__=300 "$<")" > "$@"
Ether.fs: Ether.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Everflow.fs: Everflow.glsl lygia-additions/gaussian.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
expansive\ reaction-diffusion.fs: expansive\ reaction-diffusion.glsl
	cd lygia; git apply ../'expansive reaction-diffusion.patch'
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) -fno-directives-only -D__VERSION__=300 "$<")" > "$@"
	cd lygia; git reset --hard
Gaussian\ SmoothLife.fs: Gaussian\ SmoothLife.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Iterated\ function\ system.fs: Iterated\ function\ system.glsl rand/rand.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Le\ Vortex.fs: Le\ Vortex.glsl lygia-additions/const.glsl lygia-additions/opRepeat.glsl
	cd lygia; git apply ../'Le Vortex.patch'
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) -D__VERSION__=300 "$<")" > "$@"
	cd lygia; git reset --hard
Lorenz\ system.fs: Lorenz\ system.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
MattiasCRT.fs: MattiasCRT.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Mountain\ Structures.fs: Mountain\ Structures.glsl lygia-additions/bloom.glsl lygia-additions/mengerSpongeSDF.glsl
	cd lygia; git apply ../'Mountain Structures.patch'
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) -D__VERSION__=300 "$<")" > "$@"
	cd lygia; git reset --hard
Mountains.fs: Mountains.glsl lygia-additions/gnoise.glsl
	cd lygia; git apply ../Mountains.patch
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) -D__VERSION__=300 "$<")" > "$@"
	cd lygia; git reset --hard
notebook\ drawings.fs: notebook\ drawings.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
oscilloscope\ analysis\ luminance.fs: oscilloscope\ analysis\ luminance.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Palettes.fs: Palettes.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Path\ traced\ GI.fs: Path\ traced\ GI.glsl
	cd lygia; git apply ../'Path traced GI.patch'
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) -fno-directives-only -D__VERSION__=300 "$<")" > "$@"
	cd lygia; git reset --hard
Physarum\ Polycephalum\ Simulation.fs: Physarum\ Polycephalum\ Simulation.glsl lygia-additions/const.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Rainier\ mood.fs: Rainier\ mood.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Random\ slime\ mold\ generator.fs: Random\ slime\ mold\ generator.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Shattered\ Crystal.fs: Shattered\ Crystal.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
spilled.fs: spilled.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Strange\ Cloud.fs: Strange\ Cloud.glsl lygia-additions/bloom.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Suture\ Fluid.fs: Suture\ Fluid.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
The\ Weave.fs: The\ Weave.glsl
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) "$<")" > "$@"
Transparent\ Cube\ Field.fs: Transparent\ Cube\ Field.glsl
	cd lygia; git apply ../'Transparent Cube Field.patch'
	echo "$$(pcre2grep --multiline "/\\*[^*]*\\*+(?:[^/*][^*]*\\*+)*/" "$<")\n// $(LYGIA_NOTICE)\n// $(REPOSITORY)\n$$(clang $(CLANG_OPTIONS) -fno-directives-only -D__VERSION__=300 "$<")" > "$@"
	cd lygia; git reset --hard

clean:
	rm -f $(shaders)

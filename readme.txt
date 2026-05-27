WYTERRAFORM: an unfinished Spectrobes: Origins modding tool.


Features which exist:
	- Able to unpack and repack arbitrary *.LXMF files (none of Giga Tool's limitations apply)
	- Preliminary, experimental, very incomplete ability to dump *.HIT stage collision files to a collection of Wavefront (*.obj) models

Huge thanks to Glunkus, without whose research, none of this would have been possible.



Projects:


====	src/Wyterraform
	
	The Wyterraform application proper...or at least, it would have been. Development of this GUI didn't get very far. The intent was somewhat akin to Visual Studio code's project tree and tabs...though the viability of such a GUI approach was never proven.


====	src/wytrfm
	
	Entry point for command-line usage. This was never intended to be the primary method by which Wyterraform would be used - it was primarily intended for scripting/automation purposes, e.g. unpacking or re-packing files in bulk, etc.


====	src/Wyterraform.Scriptable
	
	Contains logic for command-line usage, invoked by src/wytrfm.


====	src/CosmoLib
	
	Contains core functionality, used by above projects.
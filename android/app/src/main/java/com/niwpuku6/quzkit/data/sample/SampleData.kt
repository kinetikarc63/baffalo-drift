package com.niwpuku6.quzkit.data.sample

object SampleData {

    val stageNames = listOf(
        "Dust Flats",
        "Sage Hollow",
        "Cutbank Run",
        "Alkali Bend",
        "Stone Trough",
        "Rattler Draw",
        "Windmill Flat",
        "Chalk Coulee",
        "Ash Basin",
        "River Reserve"
    )

    val pondNames = listOf("Upper Hollow", "Middle Basin", "Lower Trough")

    const val seepName = "Cold Seep"

    val winLines = listOf(
        "The last bison drank at the cutbank and walked into the reserve.",
        "Wet hoofprints run the whole chain from the upper hollow to the river.",
        "Every head is through, and there is still water sitting in the basins."
    )

    val strainLines = listOf(
        "The herd smelled nothing but hot clay and turned off the trail.",
        "Two stops in a row came up shallow, and the bison refused the walk.",
        "Dry ground three times over is more than a thirsty herd will cross."
    )

    val dryLines = listOf(
        "The allowance ran out with the basins already cracked and pale.",
        "Not a finger of water left anywhere along the chain.",
        "The last unit burned off before the herd ever reached it."
    )

    val seasonLines = listOf(
        "The dry season closed over the flats with the herd still short of the river.",
        "Turns ran out while the bison were waiting one stop too far up the chain.",
        "The season ended, the gates went quiet, and the walk was left unfinished."
    )

    val trailNotes = listOf(
        "Shallow water burns off twice as fast as deep water.",
        "A shut gate keeps the water exactly where you poured it.",
        "The herd counts steps as well as depth before it moves.",
        "A salt lick can pull the herd onto the longer, wetter road.",
        "Water saved on an easy stage is worth a third star."
    )

    fun lineFor(lines: List<String>, seed: Int): String =
        lines[((seed % lines.size) + lines.size) % lines.size]

    fun stageName(index: Int): String =
        stageNames.getOrElse(index - 1) { stageNames.last() }

    fun pondName(order: Int): String =
        pondNames.getOrElse(order) { pondNames.last() }
}

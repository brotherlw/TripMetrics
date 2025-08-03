package org.drivers.project.data

data class SignInState(
    val isSignInSuccessful: Boolean = false,
    val signInError: String? = null
)
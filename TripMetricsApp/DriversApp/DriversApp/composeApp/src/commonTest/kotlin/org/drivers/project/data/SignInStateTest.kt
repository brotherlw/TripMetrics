package org.drivers.project.data

import kotlin.test.Test
import kotlin.test.assertEquals
import kotlin.test.assertNull

class SignInStateTest {

    @Test
    fun testDefaultValues() {
        val state = SignInState()
        assertEquals(false, state.isSignInSuccessful)
        assertNull(state.signInError)
    }

    @Test
    fun testCustomValues() {
        val state = SignInState(isSignInSuccessful = true, signInError = "Error")
        assertEquals(true, state.isSignInSuccessful)
        assertEquals("Error", state.signInError)
    }
}
